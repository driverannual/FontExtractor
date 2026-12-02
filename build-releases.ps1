param(
    [string]$Version = "1.0.0",
    [string]$OutputRoot = ""
)

$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.IO.Compression.FileSystem

$ProjectDir = if ($PSScriptRoot) { $PSScriptRoot } else { (Get-Location).Path }
$ProjectFile = Join-Path -Path $ProjectDir -ChildPath "FontExtractor.csproj"
$LauncherDir = Join-Path -Path $ProjectDir -ChildPath "Launcher"
$LauncherProject = Join-Path -Path $LauncherDir -ChildPath "FontExtractor.Launcher.csproj"
$PayloadZip = Join-Path -Path $LauncherDir -ChildPath "payload.zip"
$PayloadIdFile = Join-Path -Path $LauncherDir -ChildPath "payload.id"

if (-not (Test-Path -LiteralPath $ProjectFile)) {
    Write-Error "Arquivo FontExtractor.csproj nao encontrado em: $ProjectDir"
    exit 1
}

if (-not (Test-Path -LiteralPath $LauncherProject)) {
    Write-Error "Projeto Launcher nao encontrado em: $LauncherProject"
    exit 1
}

if ([string]::IsNullOrWhiteSpace($OutputRoot)) {
    $OutputRoot = Join-Path -Path $ProjectDir -ChildPath "Releases\v$Version"
}

if (Test-Path -LiteralPath $OutputRoot) {
    Remove-Item -LiteralPath $OutputRoot -Recurse -Force
}
New-Item -Path $OutputRoot -ItemType Directory -Force | Out-Null

$TempWorkRoot = Join-Path -Path ([System.IO.Path]::GetTempPath()) -ChildPath ("FontExtractorBuild_" + [Guid]::NewGuid().ToString("N"))
New-Item -Path $TempWorkRoot -ItemType Directory -Force | Out-Null

$Targets = @(
    @{ Platform = "x64";   Rid = "win-x64"   },
    @{ Platform = "ARM64"; Rid = "win-arm64" },
    @{ Platform = "x86";   Rid = "win-x86"   }
)

$KeepLocales = @("pt-BR", "en-US", "es-ES", "es", "zh-CN", "zh-Hans")
$LocalePattern = '^[a-z]{2,3}(-[A-Za-z]{2,5}){0,2}$'
$LicenseFile = Join-Path -Path $ProjectDir -ChildPath "LICENSE"
$Checksums = @()

try {
    $Targets | ForEach-Object {
        $plat = $_.Platform
        $rid = $_.Rid
        $packName = "FontExtractor-v$Version-$rid"
        $stagingDir = Join-Path -Path $TempWorkRoot -ChildPath ("stage_" + $rid)
        $launcherOutDir = Join-Path -Path $TempWorkRoot -ChildPath ("launcher_" + $rid)
        $finalExePath = Join-Path -Path $OutputRoot -ChildPath "$packName.exe"

        Write-Output "`n[1/2] Publicando nucleo WinUI 3 para $packName..."

        & dotnet clean $ProjectFile -c Release -p:Platform=$plat | Out-Null
        & dotnet publish $ProjectFile `
            -c Release `
            -r $rid `
            -p:Platform=$plat `
            --self-contained true `
            -p:WindowsPackageType=None `
            -p:WindowsAppSDKSelfContained=true `
            -p:DebugType=None `
            -p:DebugSymbols=false

        if ($LASTEXITCODE -ne 0) {
            Write-Error "Falha ao publicar nucleo para $packName."
            exit 1
        }

        $candidates = @(
            (Join-Path -Path $ProjectDir -ChildPath "bin\$plat\Release\net8.0-windows10.0.19041.0\$rid\publish"),
            (Join-Path -Path $ProjectDir -ChildPath "bin\Release\net8.0-windows10.0.19041.0\$rid\publish")
        )

        $publishDir = $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1

        if (-not $publishDir) {
            Write-Error "Pasta publish nao encontrada para $packName."
            exit 1
        }

        New-Item -Path $stagingDir -ItemType Directory -Force | Out-Null

        Get-ChildItem -LiteralPath $publishDir -Force | ForEach-Object {
            if ($_.Name -eq "PreviewCache") { return }

            if ($_.PSIsContainer -and ($_.Name -match $LocalePattern)) {
                if ($KeepLocales -notcontains $_.Name) { return }
            }

            Move-Item -LiteralPath $_.FullName -Destination $stagingDir -Force
        }

        if (Test-Path -LiteralPath $LicenseFile) {
            Copy-Item -LiteralPath $LicenseFile -Destination $stagingDir -Force
        }

        if (Test-Path -LiteralPath $PayloadZip) { Remove-Item -LiteralPath $PayloadZip -Force }
        if (Test-Path -LiteralPath $PayloadIdFile) { Remove-Item -LiteralPath $PayloadIdFile -Force }

        [System.IO.Compression.ZipFile]::CreateFromDirectory(
            $stagingDir,
            $PayloadZip,
            [System.IO.Compression.CompressionLevel]::Optimal,
            $false
        )

        $payloadHash = (Get-FileHash -LiteralPath $PayloadZip -Algorithm SHA256).Hash.Substring(0, 10).ToLower()
        $payloadId = "$Version-$rid-$payloadHash"
        Set-Content -LiteralPath $PayloadIdFile -Value $payloadId -Encoding UTF8 -NoNewline

        Write-Output "[2/2] Gerando executavel fechado $packName.exe..."

        $launcherObj = Join-Path -Path $LauncherDir -ChildPath "obj"
        $launcherBin = Join-Path -Path $LauncherDir -ChildPath "bin"
        if (Test-Path -LiteralPath $launcherObj) { Remove-Item -LiteralPath $launcherObj -Recurse -Force }
        if (Test-Path -LiteralPath $launcherBin) { Remove-Item -LiteralPath $launcherBin -Recurse -Force }

        & dotnet publish $LauncherProject `
            -c Release `
            -r $rid `
            -o $launcherOutDir `
            --self-contained true

        if ($LASTEXITCODE -ne 0) {
            Write-Error "Falha ao gerar executavel fechado para $packName."
            exit 1
        }

        $builtExe = Join-Path -Path $launcherOutDir -ChildPath "FontExtractor.exe"
        if (-not (Test-Path -LiteralPath $builtExe)) {
            Write-Error "Executavel nao encontrado em: $builtExe"
            exit 1
        }

        Move-Item -LiteralPath $builtExe -Destination $finalExePath -Force

        $hash = (Get-FileHash -LiteralPath $finalExePath -Algorithm SHA256).Hash.ToLower()
        $Checksums += "$hash  $packName.exe"

        Write-Output "[OK] Executavel fechado criado: $finalExePath"
    }

    $ChecksumFile = Join-Path -Path $OutputRoot -ChildPath "SHA256SUMS.txt"
    Set-Content -LiteralPath $ChecksumFile -Value $Checksums -Encoding UTF8

    Write-Output "`nPack de executaveis fechados concluido em: $OutputRoot"
}
finally {
    if (Test-Path -LiteralPath $PayloadZip) { Remove-Item -LiteralPath $PayloadZip -Force }
    if (Test-Path -LiteralPath $PayloadIdFile) { Remove-Item -LiteralPath $PayloadIdFile -Force }
    if (Test-Path -LiteralPath $TempWorkRoot) { Remove-Item -LiteralPath $TempWorkRoot -Recurse -Force }
}