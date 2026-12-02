# FontExtractor

<p align="left">
  <strong>Português (Brasil)</strong> ·
  <a href="README.en.md">English</a> ·
  <a href="README.es.md">Español</a> ·
  <a href="README.zh-CN.md">简体中文</a>
</p>

> [!IMPORTANT]
> **Aviso sobre uso de Inteligência Artificial:** Este projeto foi desenvolvido com o auxílio de Inteligência Artificial (IA, especificamente o Gemini 4 Neon) na escrita e estruturação do código. Todo o código-fonte é aberto para auditoria, revisão e melhorias pela comunidade.

**FontExtractor** é um aplicativo desktop nativo para Windows (WinUI 3 / .NET 8) criado para visualizar, selecionar e organizar localmente fontes sincronizadas pelo Adobe Creative Cloud.

![image](fontExtractor.png)

---

## Recursos

- **Interface nativa do Windows 11:** Construída em WinUI 3 com efeito Mica, barra de título integrada e layout dividido (lista de famílias à esquerda e prévia ampliada à direita).
- **Prévia em tempo real:** Teste qualquer peso, estilo (Italic/Oblique) e largura (Condensed/Extended) com frase personalizável, controle de tamanho e mapa de caracteres completo.
- **Organização automática:** Exporta apenas as fontes selecionadas, agrupadas automaticamente em subpastas por família.
- **Detecção inteligente:** Varre todos os drives do computador para localizar instalações do Adobe Fonts (`CoreSync\plugins\livetype`) ou permite apontar a pasta manualmente.
- **Multilíngue:** Interface disponível em Português (Brasil), Inglês, Espanhol e Chinês Simplificado, com troca instantânea.
- **Executável único portátil:** Disponível em `.exe` fechado para `x64`, `ARM64` e `x86`. Os arquivos de execução são extraídos em `%TEMP%` durante o uso e removidos automaticamente ao fechar o aplicativo.

---

## Download

Baixe o executável correspondente à arquitetura do seu Windows na aba **[Releases](https://github.com/driverannual/FontExtractor/releases)**:

- `FontExtractor-v1.0.0-win-x64.exe` (PCs Windows 64-bit padrão)
- `FontExtractor-v1.0.0-win-arm64.exe` (PCs Windows ARM64 / Snapdragon)
- `FontExtractor-v1.0.0-win-x86.exe` (Windows 32-bit)

---

## Como compilar a partir do código-fonte

### Pré-requisitos
- Windows 10 (1809+) ou Windows 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (`8.0.402` ou superior)

### Executar em modo de desenvolvimento
```powershell
dotnet run .\FontExtractor.csproj -p:Platform=x64
```

### Gerar o pack de releases (executáveis fechados para x64, ARM64 e x86)
```powershell
.\build-releases.ps1 -Version "1.0.0"
```

Os executáveis finais e o arquivo `SHA256SUMS.txt` serão gerados na pasta `Releases\v1.0.0\`. Para salvar em outro diretório:

```powershell
.\build-releases.ps1 -Version "1.0.0" -OutputRoot "C:\Caminho\De\Saida"
```

---

## Informações Legais

O **FontExtractor** é um projeto independente de código aberto, sem qualquer vínculo, patrocínio ou endosso da Adobe Inc. Adobe, Creative Cloud e Adobe Fonts são marcas registradas da Adobe Inc. nos Estados Unidos e em outros países.

Os arquivos de fontes acessados localmente permanecem sujeitos aos termos de licenciamento das respectivas fundições tipográficas e plataformas de origem. O uso, backup ou redistribuição desses arquivos é de inteira responsabilidade do usuário.

---

## Licença

Distribuído sob a licença **MIT**. Veja o arquivo `LICENSE` para mais detalhes.

Criado por **[driverannual](https://github.com/driverannual)**.
