using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;

namespace FontExtractor.Services;

public class LocalizationService : INotifyPropertyChanged
{
    private static readonly string LanguageConfigPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        @"FontExtractor\language.txt");

    private string _currentLanguage = "pt-BR";

    public string CurrentLanguage => _currentLanguage;

    public event PropertyChangedEventHandler? PropertyChanged;

    private static readonly Dictionary<string, Dictionary<string, string>> Translations = new(StringComparer.OrdinalIgnoreCase)
    {
        ["pt-BR"] = new()
        {
            ["TabFonts"] = "Fontes",
            ["TabOptionsAbout"] = "Opções e Sobre",
            ["SearchPlaceholder"] = "Buscar família, peso ou CC...",
            ["SelectAll"] = "Selecionar todas",
            ["Refresh"] = "Atualizar",
            ["CounterFormat"] = "{0} famílias | {1} de {2} selecionadas",
            ["EmptySourceTitle"] = "Nenhuma fonte carregada",
            ["EmptySourceMessage"] = "Configure a pasta da Adobe ou detecte automaticamente nos drives em Opções e Sobre.",
            ["GoToOptionsButton"] = "Abrir Opções",
            ["SelectFontTitle"] = "Selecione uma fonte à esquerda",
            ["SelectFontSubtitle"] = "Clique em qualquer peso na barra lateral para visualizar",
            ["NoFontLoadedTitle"] = "Nenhuma fonte carregada",
            ["NoFontLoadedSubtitle"] = "Aponte para a pasta livetype da Adobe ou detecte nos drives na aba Opções e Sobre",
            ["SampleTextHeader"] = "Frase de prévia",
            ["SampleTextPlaceholder"] = "Digite um texto para testar a fonte...",
            ["SizeLabel"] = "Tamanho",
            ["CharacterMapLabel"] = "Mapa de caracteres",
            ["PreviewMetaFormat"] = "{0} | {1} | Peso {2} | {3}",
            ["NoFontSelectedFeedback"] = "Nenhuma fonte selecionada.",
            ["NoFontInFolderFeedback"] = "Nenhuma fonte localizada na pasta configurada.",
            ["SelectAtLeastOneFeedback"] = "Marque pelo menos uma fonte antes de exportar.",
            ["ExportingFeedback"] = "Exportando fontes...",
            ["ExportedCountFormat"] = "{0} fontes exportadas em: {1}",
            ["ExportErrorFormat"] = "Erro ao exportar: {0}",
            ["OpenFolderButton"] = "Abrir pasta no Explorer",
            ["ExportButton"] = "Exportar selecionadas (por família)...",
            ["AboutSubtitle"] = "Versão 1.0.0 | Criado por driverannual",
            ["AboutDescription"] = "Utilitário desktop em WinUI 3 para visualizar, selecionar e organizar fontes sincronizadas localmente no computador.",
            ["RepositoryLabel"] = "Repositório",
            ["AboutLinksHeader"] = "Documentação e licenciamento",
            ["MitLicenseLink"] = "Exibir Licença MIT",
            ["LegalInfoLink"] = "Exibir Informações Legais",
            ["CloseButton"] = "Fechar",
            ["LegalDialogTitle"] = "Informações Legais",
            ["LegalParagraph1"] = "O FontExtractor é um projeto independente de código aberto, sem qualquer vínculo, patrocínio ou endosso da Adobe Inc. Adobe, Creative Cloud e Adobe Fonts são marcas registradas da Adobe Inc. nos Estados Unidos e em outros países.",
            ["LegalParagraph2"] = "Os arquivos de fontes acessados localmente permanecem sujeitos aos termos de licenciamento das respectivas fundições tipográficas e plataformas de origem. O uso, backup ou redistribuição desses arquivos é de inteira responsabilidade do usuário.",
            ["MitDialogTitle"] = "Licença MIT",
            ["OptionsSectionTitle"] = "Opções",
            ["AdobeLocationTitle"] = "Local da instalação Adobe",
            ["AdobeLocationDescription"] = "Detecte automaticamente em todos os discos do computador ou aponte manualmente para a pasta da Adobe.",
            ["CurrentPathLabel"] = "Pasta atual",
            ["NoInstallationFound"] = "Nenhuma instalação encontrada. Use 'Detectar nos drives' ou 'Selecionar pasta...'.",
            ["DetectDrivesButton"] = "Detectar nos drives",
            ["BrowseFolderButton"] = "Selecionar pasta...",
            ["DetectingFeedback"] = "Procurando instalações da Adobe em todos os drives...",
            ["NoLiveTypeFoundFeedback"] = "Nenhuma pasta livetype encontrada nos drives. Selecione manualmente.",
            ["DetectedSingleFeedback"] = "Instalação detectada automaticamente: {0}",
            ["MultipleInstallsTitleFormat"] = "{0} instalações encontradas",
            ["MultipleInstallsPrompt"] = "Escolha qual instalação do Adobe Fonts deseja carregar:",
            ["LoadSelectedButton"] = "Carregar selecionada",
            ["CancelButton"] = "Cancelar",
            ["LoadedFromFeedback"] = "Carregado de: {0}",
            ["SelectionCancelledFeedback"] = "Seleção cancelada.",
            ["InvalidFolderFeedback"] = "A pasta escolhida não contém arquivos do Adobe Fonts (CoreSync\\plugins\\livetype).",
            ["FolderUpdatedFeedback"] = "Pasta Adobe atualizada: {0}",
            ["LanguageTitle"] = "Idioma",
            ["LanguageDescription"] = "Altere o idioma da interface imediatamente.",
            ["LanguageComboHeader"] = "Idioma do aplicativo"
        },

        ["en-US"] = new()
        {
            ["TabFonts"] = "Fonts",
            ["TabOptionsAbout"] = "Options & About",
            ["SearchPlaceholder"] = "Search family, weight, or CC...",
            ["SelectAll"] = "Select all",
            ["Refresh"] = "Refresh",
            ["CounterFormat"] = "{0} families | {1} of {2} selected",
            ["EmptySourceTitle"] = "No fonts loaded",
            ["EmptySourceMessage"] = "Set your Adobe folder or auto-detect across all drives in Options & About.",
            ["GoToOptionsButton"] = "Open Options",
            ["SelectFontTitle"] = "Select a font on the left",
            ["SelectFontSubtitle"] = "Click any weight in the sidebar to preview",
            ["NoFontLoadedTitle"] = "No font loaded",
            ["NoFontLoadedSubtitle"] = "Point to the Adobe livetype folder or scan drives in Options & About",
            ["SampleTextHeader"] = "Preview text",
            ["SampleTextPlaceholder"] = "Type text to test the font...",
            ["SizeLabel"] = "Size",
            ["CharacterMapLabel"] = "Character map",
            ["PreviewMetaFormat"] = "{0} | {1} | Weight {2} | {3}",
            ["NoFontSelectedFeedback"] = "No font selected.",
            ["NoFontInFolderFeedback"] = "No fonts found in the configured folder.",
            ["SelectAtLeastOneFeedback"] = "Select at least one font before exporting.",
            ["ExportingFeedback"] = "Exporting fonts...",
            ["ExportedCountFormat"] = "{0} fonts exported to: {1}",
            ["ExportErrorFormat"] = "Export error: {0}",
            ["OpenFolderButton"] = "Open folder in Explorer",
            ["ExportButton"] = "Export selected (by family)...",
            ["AboutSubtitle"] = "Version 1.0.0 | Created by driverannual",
            ["AboutDescription"] = "WinUI 3 desktop utility to preview, select, and organize fonts synced locally on your computer.",
            ["RepositoryLabel"] = "Repository",
            ["AboutLinksHeader"] = "Documentation and licensing",
            ["MitLicenseLink"] = "View MIT License",
            ["LegalInfoLink"] = "View Legal Information",
            ["CloseButton"] = "Close",
            ["LegalDialogTitle"] = "Legal Information",
            ["LegalParagraph1"] = "FontExtractor is an independent open-source project with no affiliation, sponsorship, or endorsement by Adobe Inc. Adobe, Creative Cloud, and Adobe Fonts are registered trademarks of Adobe Inc. in the United States and other countries.",
            ["LegalParagraph2"] = "Locally accessed font files remain subject to the licensing terms of their respective type foundries and source platforms. The use, backup, or redistribution of these files is solely the user's responsibility.",
            ["MitDialogTitle"] = "MIT License",
            ["OptionsSectionTitle"] = "Options",
            ["AdobeLocationTitle"] = "Adobe installation location",
            ["AdobeLocationDescription"] = "Auto-detect across all drives on your PC or manually point to your Adobe folder.",
            ["CurrentPathLabel"] = "Current folder",
            ["NoInstallationFound"] = "No installation found. Use 'Detect on drives' or 'Select folder...'.",
            ["DetectDrivesButton"] = "Detect on drives",
            ["BrowseFolderButton"] = "Select folder...",
            ["DetectingFeedback"] = "Scanning all drives for Adobe installations...",
            ["NoLiveTypeFoundFeedback"] = "No livetype folder found on drives. Please select manually.",
            ["DetectedSingleFeedback"] = "Installation detected automatically: {0}",
            ["MultipleInstallsTitleFormat"] = "{0} installations found",
            ["MultipleInstallsPrompt"] = "Choose which Adobe Fonts installation to load:",
            ["LoadSelectedButton"] = "Load selected",
            ["CancelButton"] = "Cancel",
            ["LoadedFromFeedback"] = "Loaded from: {0}",
            ["SelectionCancelledFeedback"] = "Selection cancelled.",
            ["InvalidFolderFeedback"] = "The chosen folder does not contain Adobe Fonts files (CoreSync\\plugins\\livetype).",
            ["FolderUpdatedFeedback"] = "Adobe folder updated: {0}",
            ["LanguageTitle"] = "Language",
            ["LanguageDescription"] = "Change the interface language immediately.",
            ["LanguageComboHeader"] = "App language"
        },

        ["es-ES"] = new()
        {
            ["TabFonts"] = "Fuentes",
            ["TabOptionsAbout"] = "Opciones y Acerca de",
            ["SearchPlaceholder"] = "Buscar familia, peso o CC...",
            ["SelectAll"] = "Seleccionar todas",
            ["Refresh"] = "Actualizar",
            ["CounterFormat"] = "{0} familias | {1} de {2} seleccionadas",
            ["EmptySourceTitle"] = "No hay fuentes cargadas",
            ["EmptySourceMessage"] = "Configura la carpeta de Adobe o detecta automáticamente en las unidades desde Opciones y Acerca de.",
            ["GoToOptionsButton"] = "Abrir Opciones",
            ["SelectFontTitle"] = "Selecciona una fuente a la izquierda",
            ["SelectFontSubtitle"] = "Haz clic en cualquier peso de la barra lateral para previsualizar",
            ["NoFontLoadedTitle"] = "No hay fuentes cargadas",
            ["NoFontLoadedSubtitle"] = "Apunta a la carpeta livetype de Adobe o detecta en las unidades en Opciones y Acerca de",
            ["SampleTextHeader"] = "Texto de vista previa",
            ["SampleTextPlaceholder"] = "Escribe un texto para probar la fuente...",
            ["SizeLabel"] = "Tamaño",
            ["CharacterMapLabel"] = "Mapa de caracteres",
            ["PreviewMetaFormat"] = "{0} | {1} | Peso {2} | {3}",
            ["NoFontSelectedFeedback"] = "Ninguna fuente seleccionada.",
            ["NoFontInFolderFeedback"] = "No se encontraron fuentes en la carpeta configurada.",
            ["SelectAtLeastOneFeedback"] = "Marca al menos una fuente antes de exportar.",
            ["ExportingFeedback"] = "Exportando fuentes...",
            ["ExportedCountFormat"] = "{0} fuentes exportadas en: {1}",
            ["ExportErrorFormat"] = "Error al exportar: {0}",
            ["OpenFolderButton"] = "Abrir carpeta en el Explorador",
            ["ExportButton"] = "Exportar seleccionadas (por familia)...",
            ["AboutSubtitle"] = "Versión 1.0.0 | Creado por driverannual",
            ["AboutDescription"] = "Utilidad de escritorio en WinUI 3 para previsualizar, seleccionar y organizar fuentes sincronizadas localmente en el equipo.",
            ["RepositoryLabel"] = "Repositorio",
            ["AboutLinksHeader"] = "Documentación y licencia",
            ["MitLicenseLink"] = "Ver Licencia MIT",
            ["LegalInfoLink"] = "Ver Información Legal",
            ["CloseButton"] = "Cerrar",
            ["LegalDialogTitle"] = "Información Legal",
            ["LegalParagraph1"] = "FontExtractor es un proyecto independiente de código abierto, sin vínculo, patrocinio ni respaldo de Adobe Inc. Adobe, Creative Cloud y Adobe Fonts son marcas registradas de Adobe Inc. en Estados Unidos y otros países.",
            ["LegalParagraph2"] = "Los archivos de fuentes accedidos localmente siguen sujetos a los términos de licencia de sus respectivas fundiciones tipográficas y plataformas de origen. El uso, respaldo o redistribución de estos archivos es responsabilidad exclusiva del usuario.",
            ["MitDialogTitle"] = "Licencia MIT",
            ["OptionsSectionTitle"] = "Opciones",
            ["AdobeLocationTitle"] = "Ubicación de instalación de Adobe",
            ["AdobeLocationDescription"] = "Detecta automáticamente en todas las unidades del equipo o selecciona manualmente la carpeta de Adobe.",
            ["CurrentPathLabel"] = "Carpeta actual",
            ["NoInstallationFound"] = "No se encontró ninguna instalación. Usa 'Detectar en unidades' o 'Seleccionar carpeta...'.",
            ["DetectDrivesButton"] = "Detectar en unidades",
            ["BrowseFolderButton"] = "Seleccionar carpeta...",
            ["DetectingFeedback"] = "Buscando instalaciones de Adobe en todas las unidades...",
            ["NoLiveTypeFoundFeedback"] = "No se encontró ninguna carpeta livetype en las unidades. Selecciónala manualmente.",
            ["DetectedSingleFeedback"] = "Instalación detectada automáticamente: {0}",
            ["MultipleInstallsTitleFormat"] = "Se encontraron {0} instalaciones",
            ["MultipleInstallsPrompt"] = "Elige qué instalación de Adobe Fonts deseas cargar:",
            ["LoadSelectedButton"] = "Cargar seleccionada",
            ["CancelButton"] = "Cancelar",
            ["LoadedFromFeedback"] = "Cargado desde: {0}",
            ["SelectionCancelledFeedback"] = "Selección cancelada.",
            ["InvalidFolderFeedback"] = "La carpeta elegida no contiene archivos de Adobe Fonts (CoreSync\\plugins\\livetype).",
            ["FolderUpdatedFeedback"] = "Carpeta de Adobe actualizada: {0}",
            ["LanguageTitle"] = "Idioma",
            ["LanguageDescription"] = "Cambia el idioma de la interfaz al instante.",
            ["LanguageComboHeader"] = "Idioma de la aplicación"
        },

        ["zh-CN"] = new()
        {
            ["TabFonts"] = "字体",
            ["TabOptionsAbout"] = "选项与关于",
            ["SearchPlaceholder"] = "搜索字体家族、字重或 CC...",
            ["SelectAll"] = "全选",
            ["Refresh"] = "刷新",
            ["CounterFormat"] = "{0} 个家族 | 已选择 {1} / {2}",
            ["EmptySourceTitle"] = "未加载任何字体",
            ["EmptySourceMessage"] = "请在“选项与关于”中设置 Adobe 文件夹或在所有磁盘中自动检测。",
            ["GoToOptionsButton"] = "打开选项",
            ["SelectFontTitle"] = "请在左侧选择字体",
            ["SelectFontSubtitle"] = "点击侧边栏中的任意字重进行预览",
            ["NoFontLoadedTitle"] = "未加载字体",
            ["NoFontLoadedSubtitle"] = "请在“选项与关于”中指定 Adobe livetype 文件夹或扫描磁盘",
            ["SampleTextHeader"] = "预览文本",
            ["SampleTextPlaceholder"] = "输入文本以测试字体效果...",
            ["SizeLabel"] = "字号",
            ["CharacterMapLabel"] = "字符表",
            ["PreviewMetaFormat"] = "{0} | {1} | 字重 {2} | {3}",
            ["NoFontSelectedFeedback"] = "尚未选择任何字体。",
            ["NoFontInFolderFeedback"] = "在当前文件夹中未找到字体。",
            ["SelectAtLeastOneFeedback"] = "导出前请至少选择一款字体。",
            ["ExportingFeedback"] = "正在导出字体...",
            ["ExportedCountFormat"] = "已导出 {0} 款字体到：{1}",
            ["ExportErrorFormat"] = "导出失败：{0}",
            ["OpenFolderButton"] = "在资源管理器中打开文件夹",
            ["ExportButton"] = "导出所选字体（按家族分组）...",
            ["AboutSubtitle"] = "版本 1.0.0 | 作者：driverannual",
            ["AboutDescription"] = "基于 WinUI 3 的桌面工具，用于预览、筛选并按家族整理本地同步的字体文件。",
            ["RepositoryLabel"] = "代码仓库",
            ["AboutLinksHeader"] = "文档与许可",
            ["MitLicenseLink"] = "查看 MIT 许可证",
            ["LegalInfoLink"] = "查看法律声明",
            ["CloseButton"] = "关闭",
            ["LegalDialogTitle"] = "法律声明",
            ["LegalParagraph1"] = "FontExtractor 是一个独立的开源项目，与 Adobe Inc. 无任何关联、赞助或官方背书。Adobe、Creative Cloud 和 Adobe Fonts 均为 Adobe Inc. 在美国及其他国家/地区的注册商标。",
            ["LegalParagraph2"] = "本地访问的字体文件仍受各自字库厂商与来源平台的许可协议约束。使用、备份或再分发这些文件完全由用户自行承担责任。",
            ["MitDialogTitle"] = "MIT 许可证",
            ["OptionsSectionTitle"] = "选项",
            ["AdobeLocationTitle"] = "Adobe 安装位置",
            ["AdobeLocationDescription"] = "在电脑的所有磁盘中自动检测，或手动指定 Adobe 文件夹。",
            ["CurrentPathLabel"] = "当前文件夹",
            ["NoInstallationFound"] = "未找到安装目录。请使用“在磁盘中检测”或“选择文件夹...”。",
            ["DetectDrivesButton"] = "在磁盘中检测",
            ["BrowseFolderButton"] = "选择文件夹...",
            ["DetectingFeedback"] = "正在所有磁盘中搜索 Adobe 安装位置...",
            ["NoLiveTypeFoundFeedback"] = "在磁盘中未找到 livetype 文件夹，请手动选择。",
            ["DetectedSingleFeedback"] = "已自动检测到安装位置：{0}",
            ["MultipleInstallsTitleFormat"] = "找到 {0} 个安装位置",
            ["MultipleInstallsPrompt"] = "请选择要加载的 Adobe Fonts 安装位置：",
            ["LoadSelectedButton"] = "加载所选",
            ["CancelButton"] = "取消",
            ["LoadedFromFeedback"] = "已从以下位置加载：{0}",
            ["SelectionCancelledFeedback"] = "已取消选择。",
            ["InvalidFolderFeedback"] = "所选文件夹不包含 Adobe Fonts 文件 (CoreSync\\plugins\\livetype)。",
            ["FolderUpdatedFeedback"] = "Adobe 文件夹已更新：{0}",
            ["LanguageTitle"] = "语言",
            ["LanguageDescription"] = "立即切换界面显示语言。",
            ["LanguageComboHeader"] = "应用语言"
        }
    };

    public const string MitLicenseText =
        "MIT License\n\n" +
        "Copyright (c) 2026 driverannual\n\n" +
        "Permission is hereby granted, free of charge, to any person obtaining a copy " +
        "of this software and associated documentation files (the \"Software\"), to deal " +
        "in the Software without restriction, including without limitation the rights " +
        "to use, copy, modify, merge, publish, distribute, sublicense, and/or sell " +
        "copies of the Software, and to permit persons to whom the Software is " +
        "furnished to do so, subject to the following conditions:\n\n" +
        "The above copyright notice and this permission notice shall be included in all " +
        "copies or substantial portions of the Software.\n\n" +
        "THE SOFTWARE IS PROVIDED \"AS IS\", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR " +
        "IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, " +
        "FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE " +
        "AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER " +
        "LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, " +
        "OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE " +
        "SOFTWARE.";

    public LocalizationService()
    {
        var saved = LoadSavedLanguage();
        if (!string.IsNullOrEmpty(saved))
        {
            _currentLanguage = saved;
        }
        else
        {
            _currentLanguage = DetectSystemLanguage();
        }
    }

    public void SetLanguage(string langCode, bool persist = true)
    {
        if (!Translations.ContainsKey(langCode))
            langCode = "pt-BR";

        if (string.Equals(_currentLanguage, langCode, StringComparison.OrdinalIgnoreCase))
            return;

        _currentLanguage = langCode;

        if (persist)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(LanguageConfigPath)!);
                File.WriteAllText(LanguageConfigPath, _currentLanguage, Encoding.UTF8);
            }
            catch { }
        }

        RaiseAllProperties();
    }

    public string Get(string key)
    {
        if (Translations.TryGetValue(_currentLanguage, out var dict) && dict.TryGetValue(key, out var val))
            return val;

        if (Translations["pt-BR"].TryGetValue(key, out var fallback))
            return fallback;

        return key;
    }

    public string Format(string key, params object[] args) =>
        string.Format(CultureInfo.CurrentCulture, Get(key), args);

    public string TabFonts => Get("TabFonts");
    public string TabOptionsAbout => Get("TabOptionsAbout");
    public string SearchPlaceholder => Get("SearchPlaceholder");
    public string SelectAll => Get("SelectAll");
    public string Refresh => Get("Refresh");
    public string EmptySourceTitle => Get("EmptySourceTitle");
    public string EmptySourceMessage => Get("EmptySourceMessage");
    public string GoToOptionsButton => Get("GoToOptionsButton");
    public string SampleTextHeader => Get("SampleTextHeader");
    public string SampleTextPlaceholder => Get("SampleTextPlaceholder");
    public string SizeLabel => Get("SizeLabel");
    public string CharacterMapLabel => Get("CharacterMapLabel");
    public string OpenFolderButton => Get("OpenFolderButton");
    public string ExportButton => Get("ExportButton");
    public string AboutSubtitle => Get("AboutSubtitle");
    public string AboutDescription => Get("AboutDescription");
    public string RepositoryLabel => Get("RepositoryLabel");
    public string AboutLinksHeader => Get("AboutLinksHeader");
    public string MitLicenseLink => Get("MitLicenseLink");
    public string LegalInfoLink => Get("LegalInfoLink");
    public string OptionsSectionTitle => Get("OptionsSectionTitle");
    public string AdobeLocationTitle => Get("AdobeLocationTitle");
    public string AdobeLocationDescription => Get("AdobeLocationDescription");
    public string CurrentPathLabel => Get("CurrentPathLabel");
    public string DetectDrivesButton => Get("DetectDrivesButton");
    public string BrowseFolderButton => Get("BrowseFolderButton");
    public string LanguageTitle => Get("LanguageTitle");
    public string LanguageDescription => Get("LanguageDescription");
    public string LanguageComboHeader => Get("LanguageComboHeader");

    private static string? LoadSavedLanguage()
    {
        try
        {
            if (File.Exists(LanguageConfigPath))
            {
                var code = File.ReadAllText(LanguageConfigPath, Encoding.UTF8).Trim();
                if (Translations.ContainsKey(code))
                    return code;
            }
        }
        catch { }

        return null;
    }

    private static string DetectSystemLanguage()
    {
        var iso = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
        return iso switch
        {
            "pt" => "pt-BR",
            "en" => "en-US",
            "es" => "es-ES",
            "zh" => "zh-CN",
            _ => "pt-BR"
        };
    }

    private void RaiseAllProperties()
    {
        string[] propertyNames =
        [
            nameof(TabFonts),
            nameof(TabOptionsAbout),
            nameof(SearchPlaceholder),
            nameof(SelectAll),
            nameof(Refresh),
            nameof(EmptySourceTitle),
            nameof(EmptySourceMessage),
            nameof(GoToOptionsButton),
            nameof(SampleTextHeader),
            nameof(SampleTextPlaceholder),
            nameof(SizeLabel),
            nameof(CharacterMapLabel),
            nameof(OpenFolderButton),
            nameof(ExportButton),
            nameof(AboutSubtitle),
            nameof(AboutDescription),
            nameof(RepositoryLabel),
            nameof(AboutLinksHeader),
            nameof(MitLicenseLink),
            nameof(LegalInfoLink),
            nameof(OptionsSectionTitle),
            nameof(AdobeLocationTitle),
            nameof(AdobeLocationDescription),
            nameof(CurrentPathLabel),
            nameof(DetectDrivesButton),
            nameof(BrowseFolderButton),
            nameof(LanguageTitle),
            nameof(LanguageDescription),
            nameof(LanguageComboHeader)
        ];

        foreach (var prop in propertyNames)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}