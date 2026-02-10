using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using AvaloniaEdit;
using AvaloniaEdit.TextMate;
using Microsoft.Extensions.DependencyInjection;
using TextMateSharp.Grammars;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;

namespace Workbench.App.Controls;

/// <summary>
/// A read-only code editor with syntax highlighting using TextMate grammars.
/// </summary>
public class SyntaxHighlightingEditor : UserControl
{
    private readonly TextEditor _editor;
    private RegistryOptions _registryOptions;
    private TextMate.Installation? _textMateInstallation;
    private IThemeService? _themeService;
    private string? _pendingFilePath;

    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<SyntaxHighlightingEditor, string?>(nameof(Text));

    public static readonly StyledProperty<string?> FilePathProperty =
        AvaloniaProperty.Register<SyntaxHighlightingEditor, string?>(nameof(FilePath));

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public string? FilePath
    {
        get => GetValue(FilePathProperty);
        set => SetValue(FilePathProperty, value);
    }

    public SyntaxHighlightingEditor()
    {
        // Get theme service and determine initial theme
        _themeService = App.Services?.GetService<IThemeService>();
        var initialTheme = GetTextMateTheme(_themeService?.CurrentTheme?.Name ?? "Dark");
        _registryOptions = new RegistryOptions(initialTheme);

        _editor = new TextEditor
        {
            IsReadOnly = true,
            ShowLineNumbers = true,
            FontFamily = new FontFamily("Cascadia Code,Consolas,Courier New,monospace"),
            FontSize = 14,
            Background = Brushes.Transparent,
            Foreground = Brushes.LightGray, // Default foreground, TextMate will override
            HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch
        };

        // Set this control to stretch
        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch;
        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch;

        // Subscribe to theme changes
        if (_themeService != null)
        {
            _themeService.ThemeChanged += OnThemeChanged;
        }

        Content = _editor;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        // Install TextMate after attached to visual tree
        try
        {
            _textMateInstallation = _editor.InstallTextMate(_registryOptions);

            // Apply pending text (may have been set before attachment)
            if (!string.IsNullOrEmpty(Text))
            {
                _editor.Document.Text = Text;
            }

            // Apply pending file path if any
            if (!string.IsNullOrEmpty(_pendingFilePath))
            {
                ApplyGrammar();
            }
        }
        catch
        {
            // TextMate installation can fail, continue without highlighting
        }
    }

    private void OnThemeChanged(object? sender, ThemeDefinition theme)
    {
        try
        {
            var textMateTheme = GetTextMateTheme(theme.Name);
            _registryOptions = new RegistryOptions(textMateTheme);
            _textMateInstallation = _editor.InstallTextMate(_registryOptions);
            ApplyGrammar();
        }
        catch
        {
            // Ignore theme change errors
        }
    }

    private static ThemeName GetTextMateTheme(string themeName)
    {
        // Map our theme names to TextMate theme names
        return themeName switch
        {
            "Light" => ThemeName.LightPlus,
            "Solarized Light" => ThemeName.SolarizedLight,
            "Solarized Dark" => ThemeName.SolarizedDark,
            "Monokai" => ThemeName.Monokai,
            "High Contrast" => ThemeName.HighContrastDark,
            // Dark themes default to DarkPlus
            _ => ThemeName.DarkPlus
        };
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == TextProperty)
        {
            _editor.Document.Text = Text ?? string.Empty;
        }
        else if (change.Property == FilePathProperty)
        {
            _pendingFilePath = FilePath;
            ApplyGrammar();
        }
    }

    private void ApplyGrammar()
    {
        if (_textMateInstallation == null || string.IsNullOrEmpty(FilePath))
            return;

        var extension = Path.GetExtension(FilePath);
        var language = _registryOptions.GetLanguageByExtension(extension);

        if (language != null)
        {
            _textMateInstallation.SetGrammar(_registryOptions.GetScopeByLanguageId(language.Id));
        }
        else
        {
            // Try to find by file name for special files like Dockerfile, Makefile
            var fileName = Path.GetFileName(FilePath);
            language = GetLanguageByFileName(fileName);
            if (language != null)
            {
                _textMateInstallation.SetGrammar(_registryOptions.GetScopeByLanguageId(language.Id));
            }
        }
    }

    private Language? GetLanguageByFileName(string fileName)
    {
        // Handle special file names that don't have extensions
        return fileName.ToLowerInvariant() switch
        {
            "dockerfile" => _registryOptions.GetLanguageByExtension(".dockerfile"),
            "makefile" => _registryOptions.GetLanguageByExtension(".mk"),
            ".gitignore" => _registryOptions.GetLanguageByExtension(".gitignore"),
            ".editorconfig" => _registryOptions.GetLanguageByExtension(".ini"),
            _ => null
        };
    }

    protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);

        // Unsubscribe from theme changes to prevent memory leaks
        if (_themeService != null)
        {
            _themeService.ThemeChanged -= OnThemeChanged;
        }
    }
}
