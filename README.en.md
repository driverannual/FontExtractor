<p align="center">
  <a href="README.md">Português (Brasil)</a> ·
  <strong>English</strong> ·
  <a href="README.es.md">Español</a> ·
  <a href="README.zh-CN.md">简体中文</a>
</p>

# FontExtractor

> [!IMPORTANT]
> **AI Usage Notice:** This project was developed with the assistance of Artificial Intelligence (specifically Gemini 4 Neon) for code writing and structuring. All source code is open for auditing, review, and community improvements.

**FontExtractor** is a native Windows desktop application (WinUI 3 / .NET 8) built to preview, select, and locally organize fonts synced by Adobe Creative Cloud.

![image](fontExtractor.png)

---

## Features

- **Native Windows 11 interface:** Built with WinUI 3 featuring Mica backdrop, an integrated title bar, and a split layout (family list on the left and a large preview pane on the right).
- **Real-time preview:** Test any weight, style (Italic/Oblique), and width (Condensed/Extended) with customizable sample text, font size slider, and a full character map.
- **Automatic organization:** Exports only your selected fonts, automatically grouped into subfolders by family.
- **Smart detection:** Scans all drives on your computer to locate Adobe Fonts installations (`CoreSync\plugins\livetype`) or lets you select the folder manually.
- **Multilingual:** Interface available in Portuguese (Brazil), English, Spanish, and Simplified Chinese with instant switching.
- **Portable single executable:** Available as a standalone `.exe` for `x64`, `ARM64`, and `x86`. Runtime files are extracted to `%TEMP%` while running and automatically removed when you close the app.

---

## Download

Download the executable matching your Windows architecture from the **[Releases](https://github.com/driverannual/FontExtractor/releases)** page:

- `FontExtractor-v1.0.0-win-x64.exe` (Standard 64-bit Windows PCs)
- `FontExtractor-v1.0.0-win-arm64.exe` (Windows ARM64 / Snapdragon PCs)
- `FontExtractor-v1.0.0-win-x86.exe` (32-bit Windows)

---

## Building from Source

### Prerequisites
- Windows 10 (1809+) or Windows 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (`8.0.402` or later)

### Run in development mode
```powershell
dotnet run .\FontExtractor.csproj -p:Platform=x64
```

### Build the release pack (standalone executables for x64, ARM64, and x86)
```powershell
.\build-releases.ps1 -Version "1.0.0"
```

The final executables and `SHA256SUMS.txt` will be generated in `Releases\v1.0.0\`. To output to a custom directory:

```powershell
.\build-releases.ps1 -Version "1.0.0" -OutputRoot "C:\Output\Path"
```

---

## Legal Information

**FontExtractor** is an independent open-source project with no affiliation, sponsorship, or endorsement from Adobe Inc. Adobe, Creative Cloud, and Adobe Fonts are registered trademarks of Adobe Inc. in the United States and other countries.

Locally accessed font files remain subject to the licensing terms of their respective type foundries and source platforms. The use, backup, or redistribution of these files is solely the user's responsibility.

---

## License

Distributed under the **MIT** License. See the [LICENSE](LICENSE) file for more details.

Created by **[driverannual](https://github.com/driverannual)**.