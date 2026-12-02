using FontExtractor.Models;
using FontExtractor.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace FontExtractor;

public sealed partial class MainWindow : Window
{
    private readonly FontCatalogService _service = new();
    private List<AdobeFontItem> _allFonts = new();
    private Dictionary<string, AdobeFontItem> _fontsByKey = new(StringComparer.OrdinalIgnoreCase);
    private readonly ObservableCollection<FontFamilyGroup> _filteredGroups = new();
    private AdobeFontItem? _activePreviewFont;
    private string? _lastExportPath;
    private bool _isUpdatingLanguageUi;

    public PreviewSettings PreviewConfig { get; } = new();
    public LocalizationService Loc { get; } = new();

    public MainWindow()
    {
        InitializeComponent();

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);

        SyncLanguageComboBox();
        FamiliesListView.ItemsSource = _filteredGroups;
        InitializeSourceAndLoad();
    }

    private void SyncLanguageComboBox()
    {
        _isUpdatingLanguageUi = true;
        try
        {
            foreach (var item in LanguageComboBox.Items)
            {
                if (item is ComboBoxItem cbi &&
                    string.Equals(cbi.Tag as string, Loc.CurrentLanguage, StringComparison.OrdinalIgnoreCase))
                {
                    LanguageComboBox.SelectedItem = cbi;
                    break;
                }
            }
        }
        finally
        {
            _isUpdatingLanguageUi = false;
        }
    }

    private void InitializeSourceAndLoad()
    {
        var savedPath = _service.LoadSavedPath();
        if (!string.IsNullOrEmpty(savedPath))
        {
            _service.SetLiveTypeDir(savedPath, persist: false);
        }
        else if (!_service.IsValidLiveTypeDir(_service.CurrentLiveTypeDir))
        {
            var detected = _service.DetectAdobeInstallations();
            if (detected.Count > 0)
            {
                _service.SetLiveTypeDir(detected[0], persist: true);
            }
        }

        LoadCatalog();
    }

    private void LoadCatalog()
    {
        UpdateAdobePathDisplay();

        _allFonts = _service.LoadFonts(PreviewConfig);
        _fontsByKey = _allFonts.ToDictionary(f => f.UniqueKey, StringComparer.OrdinalIgnoreCase);
        ApplyFilter();

        EmptySourceInfoBar.IsOpen = _allFonts.Count == 0;

        if (_allFonts.Count > 0)
        {
            SetActivePreview(_allFonts[0]);
            ExportFeedbackText.Text = Loc.Get("NoFontSelectedFeedback");
        }
        else
        {
            ResetPreview();
            ExportFeedbackText.Text = Loc.Get("NoFontInFolderFeedback");
        }
    }

    private void UpdateAdobePathDisplay()
    {
        AdobeSourcePathText.Text = _service.IsValidLiveTypeDir(_service.CurrentLiveTypeDir)
            ? _service.CurrentLiveTypeDir
            : Loc.Get("NoInstallationFound");
    }

    private void ResetPreview()
    {
        _activePreviewFont = null;
        PreviewTitleText.Text = Loc.Get("NoFontLoadedTitle");
        PreviewFamilyText.Text = Loc.Get("NoFontLoadedSubtitle");
        PreviewBadgeBorder.Visibility = Visibility.Collapsed;
    }

    private void UpdateLocalizedDynamicTexts()
    {
        UpdateAdobePathDisplay();
        UpdateCounter();

        if (_activePreviewFont is not null)
        {
            PreviewFamilyText.Text = Loc.Format(
                "PreviewMetaFormat",
                _activePreviewFont.FamilyName,
                _activePreviewFont.Extension.TrimStart('.').ToUpper(),
                _activePreviewFont.PreviewWeight.Weight,
                _activePreviewFont.PreviewStyle);
        }
        else if (_allFonts.Count == 0)
        {
            ResetPreview();
        }
        else
        {
            PreviewTitleText.Text = Loc.Get("SelectFontTitle");
            PreviewFamilyText.Text = Loc.Get("SelectFontSubtitle");
        }

        ExportFeedbackText.Text = _allFonts.Count == 0
            ? Loc.Get("NoFontInFolderFeedback")
            : Loc.Get("NoFontSelectedFeedback");
    }

    private void ShowSourceFeedback(string message)
    {
        SourceFeedbackText.Text = message;
        SourceFeedbackText.Visibility = string.IsNullOrWhiteSpace(message)
            ? Visibility.Collapsed
            : Visibility.Visible;
    }

    private void MainNavBar_SelectionChanged(SelectorBar sender, SelectorBarSelectionChangedEventArgs args)
    {
        if (FontsViewGrid is null || OptionsAboutViewScroll is null) return;

        bool showFonts = sender.SelectedItem == FontsTab;
        FontsViewGrid.Visibility = showFonts ? Visibility.Visible : Visibility.Collapsed;
        OptionsAboutViewScroll.Visibility = showFonts ? Visibility.Collapsed : Visibility.Visible;
    }

    private void GoToOptions_Click(object sender, RoutedEventArgs e)
    {
        MainNavBar.SelectedItem = OptionsAboutTab;
    }

    private void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isUpdatingLanguageUi) return;

        if (LanguageComboBox.SelectedItem is ComboBoxItem selected && selected.Tag is string langCode)
        {
            Loc.SetLanguage(langCode, persist: true);
            UpdateLocalizedDynamicTexts();
            ShowSourceFeedback(string.Empty);
        }
    }

    private async void MitLicenseLink_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ContentDialog
        {
            Title = Loc.Get("MitDialogTitle"),
            Content = new ScrollViewer
            {
                MaxHeight = 380,
                Content = new TextBlock
                {
                    FontFamily = new Microsoft.UI.Xaml.Media.FontFamily("Consolas"),
                    FontSize = 12,
                    TextWrapping = TextWrapping.Wrap,
                    IsTextSelectionEnabled = true,
                    Text = LocalizationService.MitLicenseText
                }
            },
            CloseButtonText = Loc.Get("CloseButton"),
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = Content.XamlRoot
        };

        await dialog.ShowAsync();
    }

    private async void LegalInfoLink_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ContentDialog
        {
            Title = Loc.Get("LegalDialogTitle"),
            Content = new ScrollViewer
            {
                MaxHeight = 340,
                Content = new StackPanel
                {
                    Spacing = 12,
                    Children =
                    {
                        new TextBlock
                        {
                            Text = Loc.Get("LegalParagraph1"),
                            TextWrapping = TextWrapping.Wrap,
                            IsTextSelectionEnabled = true
                        },
                        new TextBlock
                        {
                            Text = Loc.Get("LegalParagraph2"),
                            TextWrapping = TextWrapping.Wrap,
                            IsTextSelectionEnabled = true
                        }
                    }
                }
            },
            CloseButtonText = Loc.Get("CloseButton"),
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = Content.XamlRoot
        };

        await dialog.ShowAsync();
    }

    private async void DetectDrivesButton_Click(object sender, RoutedEventArgs e)
    {
        DetectDrivesButton.IsEnabled = false;
        ShowSourceFeedback(Loc.Get("DetectingFeedback"));

        try
        {
            var foundPaths = await Task.Run(() => _service.DetectAdobeInstallations());

            if (foundPaths.Count == 0)
            {
                ShowSourceFeedback(Loc.Get("NoLiveTypeFoundFeedback"));
                return;
            }

            if (foundPaths.Count == 1)
            {
                _service.SetLiveTypeDir(foundPaths[0], persist: true);
                LoadCatalog();
                ShowSourceFeedback(Loc.Format("DetectedSingleFeedback", foundPaths[0]));
                return;
            }

            var listBox = new ListView
            {
                ItemsSource = foundPaths,
                SelectedIndex = 0,
                SelectionMode = ListViewSelectionMode.Single,
                MaxHeight = 260
            };

            var dialog = new ContentDialog
            {
                Title = Loc.Format("MultipleInstallsTitleFormat", foundPaths.Count),
                Content = new StackPanel
                {
                    Spacing = 10,
                    Children =
                    {
                        new TextBlock
                        {
                            Text = Loc.Get("MultipleInstallsPrompt"),
                            TextWrapping = TextWrapping.Wrap
                        },
                        listBox
                    }
                },
                PrimaryButtonText = Loc.Get("LoadSelectedButton"),
                CloseButtonText = Loc.Get("CancelButton"),
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = Content.XamlRoot
            };

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary && listBox.SelectedItem is string chosenPath)
            {
                _service.SetLiveTypeDir(chosenPath, persist: true);
                LoadCatalog();
                ShowSourceFeedback(Loc.Format("LoadedFromFeedback", chosenPath));
            }
            else
            {
                ShowSourceFeedback(Loc.Get("SelectionCancelledFeedback"));
            }
        }
        finally
        {
            DetectDrivesButton.IsEnabled = true;
        }
    }

    private async void BrowseAdobeButton_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FolderPicker
        {
            SuggestedStartLocation = PickerLocationId.ComputerFolder
        };
        picker.FileTypeFilter.Add("*");

        IntPtr hwnd = WindowNative.GetWindowHandle(this);
        InitializeWithWindow.Initialize(picker, hwnd);

        var folder = await picker.PickSingleFolderAsync();
        if (folder is null) return;

        var resolved = _service.ResolveLiveTypePath(folder.Path);
        if (resolved is null)
        {
            ShowSourceFeedback(Loc.Get("InvalidFolderFeedback"));
            return;
        }

        _service.SetLiveTypeDir(resolved, persist: true);
        LoadCatalog();
        ShowSourceFeedback(Loc.Format("FolderUpdatedFeedback", resolved));
    }

    private void ApplyFilter()
    {
        var query = SearchBox.Text?.Trim() ?? string.Empty;

        foreach (var oldGroup in _filteredGroups)
        {
            oldGroup.Detach();
        }
        _filteredGroups.Clear();

        var matches = string.IsNullOrEmpty(query)
            ? _allFonts
            : _allFonts.Where(f =>
                f.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                f.FamilyName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                f.InstallState.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                f.SourceFolder.Contains(query, StringComparison.OrdinalIgnoreCase));

        var grouped = matches
            .GroupBy(f => f.FamilyName, StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase);

        foreach (var group in grouped)
        {
            _filteredGroups.Add(new FontFamilyGroup(group.Key, group));
        }

        UpdateCounter();
    }

    private void SetActivePreview(AdobeFontItem font)
    {
        if (_activePreviewFont is not null)
        {
            _activePreviewFont.IsPreviewing = false;
        }

        _activePreviewFont = font;
        _activePreviewFont.IsPreviewing = true;

        PreviewTitleText.Text = font.FullName;
        PreviewFamilyText.Text = Loc.Format(
            "PreviewMetaFormat",
            font.FamilyName,
            font.Extension.TrimStart('.').ToUpper(),
            font.PreviewWeight.Weight,
            font.PreviewStyle);
        PreviewBadgeText.Text = font.BadgeText;
        PreviewBadgeBorder.Visibility = Visibility.Visible;

        PreviewMainText.FontFamily = font.PreviewFontFamily;
        PreviewMainText.FontWeight = font.PreviewWeight;
        PreviewMainText.FontStyle = font.PreviewStyle;
        PreviewMainText.FontStretch = font.PreviewStretch;

        PreviewSpecimenText.FontFamily = font.PreviewFontFamily;
        PreviewSpecimenText.FontWeight = font.PreviewWeight;
        PreviewSpecimenText.FontStyle = font.PreviewStyle;
        PreviewSpecimenText.FontStretch = font.PreviewStretch;
    }

    private FontFamilyGroup? FindGroup(FrameworkElement element)
    {
        if (element.DataContext is FontFamilyGroup group) return group;
        if (element.Tag is string familyName)
        {
            return _filteredGroups.FirstOrDefault(g =>
                string.Equals(g.FamilyName, familyName, StringComparison.OrdinalIgnoreCase));
        }
        return null;
    }

    private AdobeFontItem? FindFont(FrameworkElement element)
    {
        if (element.Tag is string key && _fontsByKey.TryGetValue(key, out var found)) return found;
        if (element.DataContext is AdobeFontItem item) return item;
        return null;
    }

    private void UpdateCounter()
    {
        int totalSelected = _allFonts.Count(f => f.IsSelected);
        StatusCounter.Text = Loc.Format("CounterFormat", _filteredGroups.Count, totalSelected, _allFonts.Count);

        int visibleTotal = _filteredGroups.Sum(g => g.Fonts.Count);
        int visibleSelected = _filteredGroups.Sum(g => g.Fonts.Count(f => f.IsSelected));

        if (visibleTotal == 0 || visibleSelected == 0)
        {
            SelectAllCheckBox.IsChecked = false;
        }
        else if (visibleSelected == visibleTotal)
        {
            SelectAllCheckBox.IsChecked = true;
        }
        else
        {
            SelectAllCheckBox.IsChecked = null;
        }
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

    private void SelectAllCheckBox_Click(object sender, RoutedEventArgs e)
    {
        bool allVisibleSelected = _filteredGroups.Count > 0 &&
                                  _filteredGroups.All(g => g.SelectionState == true);

        bool targetState = !allVisibleSelected;
        foreach (var group in _filteredGroups)
        {
            group.SetAll(targetState);
        }

        UpdateCounter();
    }

    private void FamilyExpander_Expanding(Expander sender, ExpanderExpandingEventArgs args)
    {
        var group = FindGroup(sender);
        if (group is not null && group.Fonts.Count > 0)
        {
            SetActivePreview(group.Fonts[0]);
        }
    }

    private void FamilyCheckBox_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && FindGroup(element) is { } group)
        {
            group.ToggleAll();
            UpdateCounter();
        }
    }

    private void ItemCheckBox_Click(object sender, RoutedEventArgs e)
    {
        if (sender is CheckBox cb && FindFont(cb) is { } font && cb.IsChecked == true)
        {
            SetActivePreview(font);
        }

        UpdateCounter();
    }

    private void PreviewFontButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && FindFont(element) is { } font)
        {
            SetActivePreview(font);
        }
    }

    private void Reload_Click(object sender, RoutedEventArgs e) => LoadCatalog();

    private async void ExportButton_Click(object sender, RoutedEventArgs e)
    {
        int selectedCount = _allFonts.Count(f => f.IsSelected);
        if (selectedCount == 0)
        {
            ExportFeedbackText.Text = Loc.Get("SelectAtLeastOneFeedback");
            return;
        }

        var picker = new FolderPicker
        {
            SuggestedStartLocation = PickerLocationId.Downloads
        };
        picker.FileTypeFilter.Add("*");

        IntPtr hwnd = WindowNative.GetWindowHandle(this);
        InitializeWithWindow.Initialize(picker, hwnd);

        var folder = await picker.PickSingleFolderAsync();
        if (folder is null) return;

        ExportButton.IsEnabled = false;
        OpenFolderButton.Visibility = Visibility.Collapsed;
        ExportFeedbackText.Text = Loc.Get("ExportingFeedback");

        try
        {
            int count = _service.ExportSelectedFonts(_allFonts, folder.Path);
            _lastExportPath = folder.Path;
            ExportFeedbackText.Text = Loc.Format("ExportedCountFormat", count, folder.Path);
            OpenFolderButton.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            ExportFeedbackText.Text = Loc.Format("ExportErrorFormat", ex.Message);
        }
        finally
        {
            ExportButton.IsEnabled = true;
        }
    }

    private void OpenFolderButton_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(_lastExportPath) && Directory.Exists(_lastExportPath))
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = $"\"{_lastExportPath}\"",
                UseShellExecute = true
            });
        }
    }
}