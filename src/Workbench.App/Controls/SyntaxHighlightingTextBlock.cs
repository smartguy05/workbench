using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;

namespace Workbench.App.Controls;

/// <summary>
/// A simple text display with monospace font for code files.
/// </summary>
public class SyntaxHighlightingTextBlock : SelectableTextBlock
{
    public static readonly StyledProperty<string?> SourceTextProperty =
        AvaloniaProperty.Register<SyntaxHighlightingTextBlock, string?>(nameof(SourceText));

    public static readonly StyledProperty<string?> FilePathProperty =
        AvaloniaProperty.Register<SyntaxHighlightingTextBlock, string?>(nameof(FilePath));

    public string? SourceText
    {
        get => GetValue(SourceTextProperty);
        set => SetValue(SourceTextProperty, value);
    }

    public string? FilePath
    {
        get => GetValue(FilePathProperty);
        set => SetValue(FilePathProperty, value);
    }

    public SyntaxHighlightingTextBlock()
    {
        FontFamily = new FontFamily("Cascadia Code,Consolas,Courier New,monospace");
        FontSize = 14;
        Margin = new Thickness(8);
        TextWrapping = TextWrapping.NoWrap;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SourceTextProperty)
        {
            UpdateText();
        }
    }

    private void UpdateText()
    {
        Inlines?.Clear();

        var text = SourceText;
        if (string.IsNullOrEmpty(text))
            return;

        // For now, just display the text with default foreground
        // Full syntax highlighting would require a lexer for each language
        if (Inlines != null)
        {
            Inlines.Add(new Run(text));
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        // Try to get the foreground brush from resources
        if (this.TryFindResource("ForegroundBrush", out var brush) && brush is IBrush foreground)
        {
            Foreground = foreground;
        }

        UpdateText();
    }
}
