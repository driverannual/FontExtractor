using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Windows.UI.Text;

namespace FontExtractor.Models;

public class PreviewSettings : INotifyPropertyChanged
{
    private string _sampleText = "The quick brown fox jumps over the lazy dog";
    private double _fontSize = 56;

    public string SampleText
    {
        get => _sampleText;
        set
        {
            if (_sampleText != value)
            {
                _sampleText = value;
                OnPropertyChanged();
            }
        }
    }

    public double FontSize
    {
        get => _fontSize;
        set
        {
            if (Math.Abs(_fontSize - value) > 0.1)
            {
                _fontSize = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FontSizeLabel));
            }
        }
    }

    public string FontSizeLabel => $"{(int)FontSize} px";

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public class AdobeFontItem : INotifyPropertyChanged
{
    private bool _isSelected = false;
    private bool _isPreviewing = false;

    public string UniqueKey { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string FamilyName { get; set; } = string.Empty;
    public string VariationName { get; set; } = string.Empty;
    public string InstallState { get; set; } = string.Empty;
    public string SourceFolder { get; set; } = string.Empty;
    public string SourcePath { get; set; } = string.Empty;
    public string Extension { get; set; } = ".otf";
    public bool IsVariable { get; set; }

    public FontFamily PreviewFontFamily { get; set; } = new FontFamily("Segoe UI");
    public FontWeight PreviewWeight { get; set; } = new FontWeight { Weight = 400 };
    public FontStyle PreviewStyle { get; set; } = FontStyle.Normal;
    public FontStretch PreviewStretch { get; set; } = FontStretch.Normal;

    public PreviewSettings Settings { get; set; } = new();

    public string DisplayVariation => string.IsNullOrWhiteSpace(VariationName) ? FullName : VariationName;

    public string BadgeText => IsVariable
        ? $"{SourceFolder.ToUpper()} | {InstallState} | Variable"
        : $"{SourceFolder.ToUpper()} | {InstallState}";

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected != value)
            {
                _isSelected = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsPreviewing
    {
        get => _isPreviewing;
        set
        {
            if (_isPreviewing != value)
            {
                _isPreviewing = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ActiveIndicatorVisibility));
            }
        }
    }

    public Visibility ActiveIndicatorVisibility =>
        _isPreviewing ? Visibility.Visible : Visibility.Collapsed;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public class FontFamilyGroup : INotifyPropertyChanged
{
    private bool _isBulkUpdating;

    public string FamilyName { get; }
    public ObservableCollection<AdobeFontItem> Fonts { get; }

    public FontFamilyGroup(string familyName, IEnumerable<AdobeFontItem> fonts)
    {
        FamilyName = familyName;
        Fonts = new ObservableCollection<AdobeFontItem>(fonts);

        foreach (var font in Fonts)
        {
            font.PropertyChanged += OnChildFontPropertyChanged;
        }
    }

    public bool? SelectionState
    {
        get
        {
            int selected = Fonts.Count(f => f.IsSelected);
            if (selected == 0) return false;
            if (selected == Fonts.Count) return true;
            return null;
        }
    }

    public string SelectionSummary
    {
        get
        {
            int selected = Fonts.Count(f => f.IsSelected);
            return $"{selected}/{Fonts.Count}";
        }
    }

    public void ToggleAll()
    {
        bool targetState = SelectionState != true;
        SetAll(targetState);
    }

    public void SetAll(bool isSelected)
    {
        _isBulkUpdating = true;
        try
        {
            foreach (var font in Fonts)
            {
                font.IsSelected = isSelected;
            }
        }
        finally
        {
            _isBulkUpdating = false;
        }

        NotifyGroupState();
    }

    public void Detach()
    {
        foreach (var font in Fonts)
        {
            font.PropertyChanged -= OnChildFontPropertyChanged;
        }
    }

    private void OnChildFontPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (!_isBulkUpdating && e.PropertyName == nameof(AdobeFontItem.IsSelected))
        {
            NotifyGroupState();
        }
    }

    private void NotifyGroupState()
    {
        OnPropertyChanged(nameof(SelectionState));
        OnPropertyChanged(nameof(SelectionSummary));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}