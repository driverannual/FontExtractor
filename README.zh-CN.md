<p align="center">
  <a href="README.md">Português (Brasil)</a> ·
  <a href="README.en.md">English</a> ·
  <a href="README.es.md">Español</a> ·
  <strong>简体中文</strong>
</p>

# FontExtractor

> [!IMPORTANT]
> **人工智能使用说明：** 本项目在代码编写和结构设计过程中借助了人工智能（具体为 Gemini 4 Neon）的辅助。所有源代码均已开源，欢迎社区审计、审查与改进。

**FontExtractor** 是一款基于 WinUI 3 / .NET 8 开发的原生 Windows 桌面应用，用于在本地预览、筛选和整理通过 Adobe Creative Cloud 同步的字体文件。

![image](fontExtractor.png)

---

## 主要功能

- **原生 Windows 11 界面：** 采用 WinUI 3 构建，支持 Mica 云母效果、一体化标题栏以及分栏布局（左侧为字体家族列表，右侧为大尺寸预览区）。
- **实时预览：** 支持自定义预览文本、字号滑块和完整字符表，准确展示任意字重、样式（Italic/Oblique）及字宽（Condensed/Extended）。
- **自动分类导出：** 仅导出勾选的字体，并自动按字体家族归类到对应子文件夹中。
- **智能路径检测：** 自动扫描电脑中的所有磁盘以定位 Adobe Fonts 目录（`CoreSync\plugins\livetype`），也支持手动选择文件夹。
- **多语言界面：** 内置葡萄牙语（巴西）、英语、西班牙语和简体中文，可即时切换。
- **单文件便携版：** 提供 `x64`、`ARM64` 和 `x86` 独立 `.exe` 可执行文件。运行时文件会临时解压至 `%TEMP%`，关闭应用后自动清理。

---

## 下载

前往 **[Releases](https://github.com/driverannual/FontExtractor/releases)** 页面下载对应 Windows 架构的可执行文件：

- `FontExtractor-v1.0.0-win-x64.exe`（标准 64 位 Windows 电脑）
- `FontExtractor-v1.0.0-win-arm64.exe`（Windows ARM64 / 骁龙设备）
- `FontExtractor-v1.0.0-win-x86.exe`（32 位 Windows 系统）

---

## 从源码编译

### 环境要求
- Windows 10 (1809+) 或 Windows 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)（`8.0.402` 或更高版本）

### 开发模式运行
```powershell
dotnet run .\FontExtractor.csproj -p:Platform=x64
```

### 生成发布包（x64、ARM64 和 x86 独立可执行文件）
```powershell
.\build-releases.ps1 -Version "1.0.0"
```

最终的可执行文件和 `SHA256SUMS.txt` 将输出到 `Releases\v1.0.0\` 目录。如需指定其他输出路径：

```powershell
.\build-releases.ps1 -Version "1.0.0" -OutputRoot "C:\Output\Path"
```

---

## 法律声明

**FontExtractor** 是一个独立的开源项目，与 Adobe Inc. 无任何关联、赞助或官方背书。Adobe、Creative Cloud 和 Adobe Fonts 均为 Adobe Inc. 在美国及其他国家/地区的注册商标。

本地访问的字体文件仍受各自字库厂商及来源平台许可协议的约束。使用、备份或再分发这些文件均由用户自行承担责任。

---

## 许可证

本项目基于 **MIT** 许可证开源，详情请参阅 [LICENSE](LICENSE) 文件。

由 **[driverannual](https://github.com/driverannual)** 创建。