using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace Workbench.App.Controls;

/// <summary>
/// A simple markdown viewer control that renders markdown as formatted text.
/// </summary>
public class MarkdownViewer : UserControl
{
    public static readonly StyledProperty<string?> MarkdownProperty =
        AvaloniaProperty.Register<MarkdownViewer, string?>(nameof(Markdown));

    public string? Markdown
    {
        get => GetValue(MarkdownProperty);
        set => SetValue(MarkdownProperty, value);
    }

    private readonly StackPanel _container;
    private readonly MarkdownPipeline _pipeline;

    public MarkdownViewer()
    {
        _container = new StackPanel { Spacing = 8 };
        _pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .Build();

        Content = new ScrollViewer
        {
            Content = _container,
            HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
            Padding = new Thickness(16)
        };
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == MarkdownProperty)
        {
            RenderMarkdown();
        }
    }

    private void RenderMarkdown()
    {
        _container.Children.Clear();

        if (string.IsNullOrEmpty(Markdown))
            return;

        var document = Markdig.Markdown.Parse(Markdown, _pipeline);

        foreach (var block in document)
        {
            var control = RenderBlock(block);
            if (control != null)
                _container.Children.Add(control);
        }
    }

    private Control? RenderBlock(Block block)
    {
        return block switch
        {
            HeadingBlock heading => RenderHeading(heading),
            ParagraphBlock paragraph => RenderParagraph(paragraph),
            CodeBlock codeBlock => RenderCodeBlock(codeBlock),
            QuoteBlock quote => RenderQuote(quote),
            ListBlock list => RenderList(list),
            ThematicBreakBlock => RenderHorizontalRule(),
            _ => RenderUnknownBlock(block)
        };
    }

    private Control RenderHeading(HeadingBlock heading)
    {
        var textBlock = new SelectableTextBlock
        {
            TextWrapping = TextWrapping.Wrap,
            FontWeight = FontWeight.Bold,
            Foreground = GetBrush("ForegroundBrush"),
            FontSize = heading.Level switch
            {
                1 => 28,
                2 => 24,
                3 => 20,
                4 => 18,
                5 => 16,
                _ => 14
            },
            Margin = new Thickness(0, heading.Level <= 2 ? 16 : 8, 0, 4)
        };

        RenderInlines(textBlock.Inlines, heading.Inline);
        return textBlock;
    }

    private Control RenderParagraph(ParagraphBlock paragraph)
    {
        var textBlock = new SelectableTextBlock
        {
            TextWrapping = TextWrapping.Wrap,
            Foreground = GetBrush("ForegroundBrush"),
            FontSize = 14,
            LineHeight = 22
        };

        RenderInlines(textBlock.Inlines, paragraph.Inline);
        return textBlock;
    }

    private Control RenderCodeBlock(CodeBlock codeBlock)
    {
        string code;
        if (codeBlock is FencedCodeBlock fenced)
        {
            code = fenced.Lines.ToString();
        }
        else
        {
            code = codeBlock.Lines.ToString();
        }

        return new Border
        {
            Background = GetBrush("PanelBackgroundBrush"),
            CornerRadius = new CornerRadius(4),
            Padding = new Thickness(12),
            Child = new SelectableTextBlock
            {
                Text = code.TrimEnd(),
                FontFamily = new FontFamily("Cascadia Code,Consolas,Courier New,monospace"),
                FontSize = 13,
                Foreground = GetBrush("ForegroundBrush"),
                TextWrapping = TextWrapping.NoWrap
            }
        };
    }

    private Control RenderQuote(QuoteBlock quote)
    {
        var panel = new StackPanel { Spacing = 4 };

        foreach (var block in quote)
        {
            var control = RenderBlock(block);
            if (control != null)
                panel.Children.Add(control);
        }

        return new Border
        {
            BorderBrush = GetBrush("AccentBrush"),
            BorderThickness = new Thickness(3, 0, 0, 0),
            Padding = new Thickness(12, 4, 0, 4),
            Opacity = 0.8,
            Child = panel
        };
    }

    private Control RenderList(ListBlock list)
    {
        var panel = new StackPanel { Spacing = 4 };
        int index = 1;

        foreach (var item in list)
        {
            if (item is ListItemBlock listItem)
            {
                var itemPanel = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal };

                var bullet = list.IsOrdered
                    ? $"{index++}."
                    : "\u2022"; // bullet character

                itemPanel.Children.Add(new TextBlock
                {
                    Text = bullet,
                    Width = 24,
                    Foreground = GetBrush("ForegroundBrush"),
                    FontSize = 14
                });

                var contentPanel = new StackPanel { Spacing = 2 };
                foreach (var block in listItem)
                {
                    var control = RenderBlock(block);
                    if (control != null)
                        contentPanel.Children.Add(control);
                }
                itemPanel.Children.Add(contentPanel);

                panel.Children.Add(itemPanel);
            }
        }

        return new Border
        {
            Padding = new Thickness(8, 0, 0, 0),
            Child = panel
        };
    }

    private Control RenderHorizontalRule()
    {
        return new Border
        {
            Height = 1,
            Background = GetBrush("SplitterBrush"),
            Margin = new Thickness(0, 8, 0, 8)
        };
    }

    private Control RenderUnknownBlock(Block block)
    {
        return new TextBlock
        {
            Text = block.ToString(),
            Foreground = GetBrush("ForegroundBrush"),
            FontSize = 14,
            TextWrapping = TextWrapping.Wrap
        };
    }

    private void RenderInlines(InlineCollection? inlines, ContainerInline? container)
    {
        if (inlines == null || container == null) return;

        foreach (var inline in container)
        {
            RenderInline(inlines, inline);
        }
    }

    private void RenderInline(InlineCollection inlines, Markdig.Syntax.Inlines.Inline inline)
    {
        switch (inline)
        {
            case LiteralInline literal:
                inlines.Add(new Run(literal.Content.ToString()));
                break;

            case EmphasisInline emphasis:
                foreach (var child in emphasis)
                {
                    if (child is LiteralInline lit)
                    {
                        var run = new Run(lit.Content.ToString());
                        if (emphasis.DelimiterCount == 2) // bold
                            run.FontWeight = FontWeight.Bold;
                        else // italic
                            run.FontStyle = FontStyle.Italic;
                        inlines.Add(run);
                    }
                    else
                    {
                        RenderInline(inlines, child);
                    }
                }
                break;

            case CodeInline code:
                var codeRun = new Run(code.Content)
                {
                    FontFamily = new FontFamily("Cascadia Code,Consolas,Courier New,monospace"),
                    Background = GetBrush("PanelBackgroundBrush")
                };
                inlines.Add(codeRun);
                break;

            case LinkInline link:
                var linkText = link.FirstChild is LiteralInline linkLiteral
                    ? linkLiteral.Content.ToString()
                    : link.Url ?? "";
                var linkRun = new Run(linkText)
                {
                    Foreground = GetBrush("AccentBrush"),
                    TextDecorations = TextDecorations.Underline
                };
                inlines.Add(linkRun);
                break;

            case LineBreakInline:
                inlines.Add(new LineBreak());
                break;

            case ContainerInline container:
                foreach (var child in container)
                {
                    RenderInline(inlines, child);
                }
                break;
        }
    }

    private IBrush GetBrush(string key)
    {
        if (this.TryFindResource(key, out var resource) && resource is IBrush brush)
            return brush;
        return Brushes.Gray;
    }
}
