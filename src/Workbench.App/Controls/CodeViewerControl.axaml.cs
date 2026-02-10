using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using System.Text;

namespace Workbench.App.Controls;

public partial class CodeViewerControl : UserControl
{
    private SelectableTextBlock? _lineNumbersBlock;
    private SelectableTextBlock? _codeBlock;

    public static readonly StyledProperty<string?> SourceTextProperty =
        AvaloniaProperty.Register<CodeViewerControl, string?>(nameof(SourceText));

    public static readonly StyledProperty<string?> FilePathProperty =
        AvaloniaProperty.Register<CodeViewerControl, string?>(nameof(FilePath));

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

    public CodeViewerControl()
    {
        InitializeComponent();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        _lineNumbersBlock = this.FindControl<SelectableTextBlock>("LineNumbersBlock");
        _codeBlock = this.FindControl<SelectableTextBlock>("CodeBlock");

        UpdateContent();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SourceTextProperty || change.Property == FilePathProperty)
        {
            UpdateContent();
        }
    }

    private void UpdateContent()
    {
        if (_lineNumbersBlock == null || _codeBlock == null)
            return;

        var text = SourceText;
        if (string.IsNullOrEmpty(text))
        {
            _lineNumbersBlock.Text = string.Empty;
            _codeBlock.Inlines?.Clear();
            return;
        }

        // Generate line numbers
        var lines = text.Split('\n');
        var lineCount = lines.Length;
        var lineNumberWidth = lineCount.ToString().Length;

        var lineNumbers = new StringBuilder();
        for (int i = 1; i <= lineCount; i++)
        {
            lineNumbers.AppendLine(i.ToString().PadLeft(lineNumberWidth));
        }
        _lineNumbersBlock.Text = lineNumbers.ToString().TrimEnd();

        // Apply syntax highlighting
        ApplySyntaxHighlighting(text);
    }

    private void ApplySyntaxHighlighting(string text)
    {
        if (_codeBlock?.Inlines == null)
            return;

        _codeBlock.Inlines.Clear();

        // Get colors from resources
        var foreground = GetBrush("ForegroundBrush", Brushes.LightGray);
        var keyword = GetBrush("SyntaxKeywordBrush", Brushes.CornflowerBlue);
        var stringLiteral = GetBrush("SyntaxStringBrush", Brushes.LightSalmon);
        var comment = GetBrush("SyntaxCommentBrush", Brushes.MediumSeaGreen);
        var number = GetBrush("SyntaxNumberBrush", Brushes.LightGreen);
        var typeName = GetBrush("SyntaxTypeBrush", Brushes.MediumTurquoise);
        var methodName = GetBrush("SyntaxMethodBrush", Brushes.LightGoldenrodYellow);

        var extension = Path.GetExtension(FilePath)?.ToLowerInvariant() ?? "";
        var highlighter = GetHighlighter(extension);

        highlighter(text, _codeBlock.Inlines, foreground, keyword, stringLiteral, comment, number, typeName, methodName);
    }

    private IBrush GetBrush(string resourceKey, IBrush fallback)
    {
        if (this.TryFindResource(resourceKey, out var resource) && resource is IBrush brush)
            return brush;
        return fallback;
    }

    private delegate void HighlightAction(string text, InlineCollection inlines,
        IBrush foreground, IBrush keyword, IBrush stringLiteral, IBrush comment, IBrush number, IBrush typeName, IBrush methodName);

    private HighlightAction GetHighlighter(string extension)
    {
        return extension switch
        {
            ".cs" => HighlightCSharp,
            ".js" or ".ts" or ".jsx" or ".tsx" => HighlightJavaScript,
            ".py" => HighlightPython,
            ".json" => HighlightJson,
            ".xml" or ".axaml" or ".xaml" or ".html" or ".htm" => HighlightXml,
            ".css" or ".scss" or ".less" => HighlightCss,
            ".sql" => HighlightSql,
            ".sh" or ".bash" => HighlightShell,
            ".go" => HighlightGo,
            ".rs" => HighlightRust,
            ".java" or ".kt" => HighlightJava,
            ".cpp" or ".c" or ".h" or ".hpp" => HighlightCpp,
            _ => HighlightPlainText
        };
    }

    private static readonly HashSet<string> CSharpKeywords = new(StringComparer.Ordinal)
    {
        "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
        "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else",
        "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for",
        "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock",
        "long", "namespace", "new", "null", "object", "operator", "out", "override", "params",
        "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short",
        "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true",
        "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual",
        "void", "volatile", "while", "var", "async", "await", "partial", "where", "get", "set",
        "add", "remove", "yield", "global", "value", "alias", "ascending", "descending", "from",
        "group", "into", "join", "let", "on", "orderby", "select", "when", "record", "init",
        "required", "file", "scoped", "with", "and", "or", "not", "nameof"
    };

    private void HighlightCSharp(string text, InlineCollection inlines,
        IBrush foreground, IBrush keyword, IBrush stringLiteral, IBrush comment, IBrush number, IBrush typeName, IBrush methodName)
    {
        int i = 0;
        var sb = new StringBuilder();
        int genericDepth = 0; // Track nested generic brackets

        void FlushBuffer(IBrush brush)
        {
            if (sb.Length > 0)
            {
                inlines.Add(new Run(sb.ToString()) { Foreground = brush });
                sb.Clear();
            }
        }

        // Look ahead to check what follows an identifier (skipping whitespace)
        char PeekNextNonWhitespace(int fromIndex)
        {
            while (fromIndex < text.Length && char.IsWhiteSpace(text[fromIndex]))
                fromIndex++;
            return fromIndex < text.Length ? text[fromIndex] : '\0';
        }

        while (i < text.Length)
        {
            // Single-line comment
            if (i < text.Length - 1 && text[i] == '/' && text[i + 1] == '/')
            {
                FlushBuffer(foreground);
                var start = i;
                while (i < text.Length && text[i] != '\n')
                    i++;
                inlines.Add(new Run(text[start..i]) { Foreground = comment });
                continue;
            }

            // Multi-line comment
            if (i < text.Length - 1 && text[i] == '/' && text[i + 1] == '*')
            {
                FlushBuffer(foreground);
                var start = i;
                i += 2;
                while (i < text.Length - 1 && !(text[i] == '*' && text[i + 1] == '/'))
                    i++;
                if (i < text.Length - 1) i += 2;
                inlines.Add(new Run(text[start..i]) { Foreground = comment });
                continue;
            }

            // String literals
            if (text[i] == '"')
            {
                FlushBuffer(foreground);
                var start = i;
                i++;
                // Check for verbatim string
                bool verbatim = start > 0 && text[start - 1] == '@';
                while (i < text.Length)
                {
                    if (text[i] == '"')
                    {
                        if (verbatim && i + 1 < text.Length && text[i + 1] == '"')
                            i += 2;
                        else
                        {
                            i++;
                            break;
                        }
                    }
                    else if (!verbatim && text[i] == '\\' && i + 1 < text.Length)
                        i += 2;
                    else
                        i++;
                }
                inlines.Add(new Run(text[start..i]) { Foreground = stringLiteral });
                continue;
            }

            // Character literals
            if (text[i] == '\'')
            {
                FlushBuffer(foreground);
                var start = i;
                i++;
                while (i < text.Length && text[i] != '\'')
                {
                    if (text[i] == '\\' && i + 1 < text.Length)
                        i += 2;
                    else
                        i++;
                }
                if (i < text.Length) i++;
                inlines.Add(new Run(text[start..i]) { Foreground = stringLiteral });
                continue;
            }

            // Track generic brackets
            if (text[i] == '<')
            {
                // Check if this looks like a generic (preceded by identifier or other >)
                int j = i - 1;
                while (j >= 0 && char.IsWhiteSpace(text[j])) j--;
                if (j >= 0 && (char.IsLetterOrDigit(text[j]) || text[j] == '>' || text[j] == '?'))
                {
                    genericDepth++;
                }
                FlushBuffer(foreground);
                inlines.Add(new Run("<") { Foreground = foreground });
                i++;
                continue;
            }

            if (text[i] == '>')
            {
                FlushBuffer(foreground);
                inlines.Add(new Run(">") { Foreground = foreground });
                if (genericDepth > 0) genericDepth--;
                i++;
                continue;
            }

            // Numbers
            if (char.IsDigit(text[i]) || (text[i] == '.' && i + 1 < text.Length && char.IsDigit(text[i + 1])))
            {
                FlushBuffer(foreground);
                var start = i;
                while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '.' || text[i] == '_'))
                    i++;
                inlines.Add(new Run(text[start..i]) { Foreground = number });
                continue;
            }

            // Identifiers and keywords
            if (char.IsLetter(text[i]) || text[i] == '_' || text[i] == '@')
            {
                FlushBuffer(foreground);
                var start = i;
                if (text[i] == '@') i++; // verbatim identifier
                while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '_'))
                    i++;
                var word = text[start..i];
                var cleanWord = word.TrimStart('@');

                // Check what follows to determine if it's a method call
                var nextChar = PeekNextNonWhitespace(i);
                bool isMethodCall = nextChar == '(' || nextChar == '<';

                if (CSharpKeywords.Contains(cleanWord))
                    inlines.Add(new Run(word) { Foreground = keyword });
                else if (genericDepth > 0) // Inside generic brackets - always a type
                    inlines.Add(new Run(word) { Foreground = typeName });
                else if (isMethodCall) // Method call (followed by ( or <)
                    inlines.Add(new Run(word) { Foreground = methodName });
                else if (char.IsUpper(cleanWord[0])) // Likely a type name
                    inlines.Add(new Run(word) { Foreground = typeName });
                else
                    inlines.Add(new Run(word) { Foreground = foreground });
                continue;
            }

            sb.Append(text[i]);
            i++;
        }

        FlushBuffer(foreground);
    }

    private void HighlightJavaScript(string text, InlineCollection inlines,
        IBrush foreground, IBrush keyword, IBrush stringLiteral, IBrush comment, IBrush number, IBrush typeName, IBrush methodName)
    {
        var jsKeywords = new HashSet<string> {
            "break", "case", "catch", "class", "const", "continue", "debugger", "default", "delete",
            "do", "else", "export", "extends", "false", "finally", "for", "function", "if", "import",
            "in", "instanceof", "let", "new", "null", "return", "super", "switch", "this", "throw",
            "true", "try", "typeof", "undefined", "var", "void", "while", "with", "yield", "async",
            "await", "static", "get", "set", "of", "enum", "implements", "interface", "package",
            "private", "protected", "public", "type", "any", "boolean", "number", "string", "symbol"
        };
        HighlightCStyle(text, inlines, foreground, keyword, stringLiteral, comment, number, typeName, methodName, jsKeywords);
    }

    private void HighlightPython(string text, InlineCollection inlines,
        IBrush foreground, IBrush keyword, IBrush stringLiteral, IBrush comment, IBrush number, IBrush typeName, IBrush methodName)
    {
        var pyKeywords = new HashSet<string> {
            "and", "as", "assert", "async", "await", "break", "class", "continue", "def", "del",
            "elif", "else", "except", "False", "finally", "for", "from", "global", "if", "import",
            "in", "is", "lambda", "None", "nonlocal", "not", "or", "pass", "raise", "return",
            "True", "try", "while", "with", "yield", "self", "cls"
        };

        int i = 0;
        var sb = new StringBuilder();

        void FlushBuffer(IBrush brush)
        {
            if (sb.Length > 0)
            {
                inlines.Add(new Run(sb.ToString()) { Foreground = brush });
                sb.Clear();
            }
        }

        while (i < text.Length)
        {
            // Comment
            if (text[i] == '#')
            {
                FlushBuffer(foreground);
                var start = i;
                while (i < text.Length && text[i] != '\n')
                    i++;
                inlines.Add(new Run(text[start..i]) { Foreground = comment });
                continue;
            }

            // Triple-quoted strings
            if (i + 2 < text.Length && ((text[i] == '"' && text[i+1] == '"' && text[i+2] == '"') ||
                                        (text[i] == '\'' && text[i+1] == '\'' && text[i+2] == '\'')))
            {
                FlushBuffer(foreground);
                var quote = text[i];
                var start = i;
                i += 3;
                while (i + 2 < text.Length && !(text[i] == quote && text[i+1] == quote && text[i+2] == quote))
                    i++;
                if (i + 2 < text.Length) i += 3;
                inlines.Add(new Run(text[start..i]) { Foreground = stringLiteral });
                continue;
            }

            // String literals
            if (text[i] == '"' || text[i] == '\'')
            {
                FlushBuffer(foreground);
                var quote = text[i];
                var start = i;
                i++;
                while (i < text.Length && text[i] != quote && text[i] != '\n')
                {
                    if (text[i] == '\\' && i + 1 < text.Length)
                        i += 2;
                    else
                        i++;
                }
                if (i < text.Length && text[i] == quote) i++;
                inlines.Add(new Run(text[start..i]) { Foreground = stringLiteral });
                continue;
            }

            // Numbers
            if (char.IsDigit(text[i]))
            {
                FlushBuffer(foreground);
                var start = i;
                while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '.' || text[i] == '_'))
                    i++;
                inlines.Add(new Run(text[start..i]) { Foreground = number });
                continue;
            }

            // Identifiers
            if (char.IsLetter(text[i]) || text[i] == '_')
            {
                FlushBuffer(foreground);
                var start = i;
                while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '_'))
                    i++;
                var word = text[start..i];
                if (pyKeywords.Contains(word))
                    inlines.Add(new Run(word) { Foreground = keyword });
                else if (char.IsUpper(word[0]))
                    inlines.Add(new Run(word) { Foreground = typeName });
                else
                    inlines.Add(new Run(word) { Foreground = foreground });
                continue;
            }

            sb.Append(text[i]);
            i++;
        }

        FlushBuffer(foreground);
    }

    private void HighlightJson(string text, InlineCollection inlines,
        IBrush foreground, IBrush keyword, IBrush stringLiteral, IBrush comment, IBrush number, IBrush typeName, IBrush methodName)
    {
        int i = 0;
        var sb = new StringBuilder();

        void FlushBuffer(IBrush brush)
        {
            if (sb.Length > 0)
            {
                inlines.Add(new Run(sb.ToString()) { Foreground = brush });
                sb.Clear();
            }
        }

        while (i < text.Length)
        {
            // String
            if (text[i] == '"')
            {
                FlushBuffer(foreground);
                var start = i;
                i++;
                while (i < text.Length && text[i] != '"')
                {
                    if (text[i] == '\\' && i + 1 < text.Length)
                        i += 2;
                    else
                        i++;
                }
                if (i < text.Length) i++;
                // Check if this is a key (followed by :)
                var j = i;
                while (j < text.Length && char.IsWhiteSpace(text[j])) j++;
                var brush = (j < text.Length && text[j] == ':') ? typeName : stringLiteral;
                inlines.Add(new Run(text[start..i]) { Foreground = brush });
                continue;
            }

            // Numbers
            if (char.IsDigit(text[i]) || (text[i] == '-' && i + 1 < text.Length && char.IsDigit(text[i + 1])))
            {
                FlushBuffer(foreground);
                var start = i;
                if (text[i] == '-') i++;
                while (i < text.Length && (char.IsDigit(text[i]) || text[i] == '.' || text[i] == 'e' || text[i] == 'E' || text[i] == '+' || text[i] == '-'))
                    i++;
                inlines.Add(new Run(text[start..i]) { Foreground = number });
                continue;
            }

            // Keywords: true, false, null
            if (i + 4 <= text.Length && text.Substring(i, 4) == "true")
            {
                FlushBuffer(foreground);
                inlines.Add(new Run("true") { Foreground = keyword });
                i += 4;
                continue;
            }
            if (i + 5 <= text.Length && text.Substring(i, 5) == "false")
            {
                FlushBuffer(foreground);
                inlines.Add(new Run("false") { Foreground = keyword });
                i += 5;
                continue;
            }
            if (i + 4 <= text.Length && text.Substring(i, 4) == "null")
            {
                FlushBuffer(foreground);
                inlines.Add(new Run("null") { Foreground = keyword });
                i += 4;
                continue;
            }

            sb.Append(text[i]);
            i++;
        }

        FlushBuffer(foreground);
    }

    private void HighlightXml(string text, InlineCollection inlines,
        IBrush foreground, IBrush keyword, IBrush stringLiteral, IBrush comment, IBrush number, IBrush typeName, IBrush methodName)
    {
        int i = 0;
        var sb = new StringBuilder();

        void FlushBuffer(IBrush brush)
        {
            if (sb.Length > 0)
            {
                inlines.Add(new Run(sb.ToString()) { Foreground = brush });
                sb.Clear();
            }
        }

        while (i < text.Length)
        {
            // Comment
            if (i + 3 < text.Length && text.Substring(i, 4) == "<!--")
            {
                FlushBuffer(foreground);
                var start = i;
                i += 4;
                while (i + 2 < text.Length && text.Substring(i, 3) != "-->")
                    i++;
                if (i + 2 < text.Length) i += 3;
                inlines.Add(new Run(text[start..i]) { Foreground = comment });
                continue;
            }

            // Tag
            if (text[i] == '<')
            {
                FlushBuffer(foreground);
                inlines.Add(new Run("<") { Foreground = foreground });
                i++;

                // Closing tag slash or processing instruction
                if (i < text.Length && (text[i] == '/' || text[i] == '?' || text[i] == '!'))
                {
                    inlines.Add(new Run(text[i].ToString()) { Foreground = foreground });
                    i++;
                }

                // Tag name
                var nameStart = i;
                while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == ':' || text[i] == '.' || text[i] == '-' || text[i] == '_'))
                    i++;
                if (i > nameStart)
                    inlines.Add(new Run(text[nameStart..i]) { Foreground = keyword });

                // Attributes
                while (i < text.Length && text[i] != '>' && !(text[i] == '/' && i + 1 < text.Length && text[i + 1] == '>') && !(text[i] == '?' && i + 1 < text.Length && text[i + 1] == '>'))
                {
                    // Whitespace
                    if (char.IsWhiteSpace(text[i]))
                    {
                        inlines.Add(new Run(text[i].ToString()) { Foreground = foreground });
                        i++;
                        continue;
                    }

                    // Attribute name
                    var attrStart = i;
                    while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == ':' || text[i] == '.' || text[i] == '-' || text[i] == '_'))
                        i++;
                    if (i > attrStart)
                        inlines.Add(new Run(text[attrStart..i]) { Foreground = typeName });

                    // =
                    if (i < text.Length && text[i] == '=')
                    {
                        inlines.Add(new Run("=") { Foreground = foreground });
                        i++;
                    }

                    // Attribute value
                    if (i < text.Length && (text[i] == '"' || text[i] == '\''))
                    {
                        var quote = text[i];
                        var valStart = i;
                        i++;
                        while (i < text.Length && text[i] != quote)
                            i++;
                        if (i < text.Length) i++;
                        inlines.Add(new Run(text[valStart..i]) { Foreground = stringLiteral });
                    }
                }

                // Closing
                if (i < text.Length && text[i] == '/')
                {
                    inlines.Add(new Run("/") { Foreground = foreground });
                    i++;
                }
                if (i < text.Length && text[i] == '?')
                {
                    inlines.Add(new Run("?") { Foreground = foreground });
                    i++;
                }
                if (i < text.Length && text[i] == '>')
                {
                    inlines.Add(new Run(">") { Foreground = foreground });
                    i++;
                }
                continue;
            }

            sb.Append(text[i]);
            i++;
        }

        FlushBuffer(foreground);
    }

    private void HighlightCStyle(string text, InlineCollection inlines,
        IBrush foreground, IBrush keyword, IBrush stringLiteral, IBrush comment, IBrush number, IBrush typeName, IBrush methodName,
        HashSet<string> keywords)
    {
        int i = 0;
        var sb = new StringBuilder();

        void FlushBuffer(IBrush brush)
        {
            if (sb.Length > 0)
            {
                inlines.Add(new Run(sb.ToString()) { Foreground = brush });
                sb.Clear();
            }
        }

        while (i < text.Length)
        {
            // Single-line comment
            if (i < text.Length - 1 && text[i] == '/' && text[i + 1] == '/')
            {
                FlushBuffer(foreground);
                var start = i;
                while (i < text.Length && text[i] != '\n')
                    i++;
                inlines.Add(new Run(text[start..i]) { Foreground = comment });
                continue;
            }

            // Multi-line comment
            if (i < text.Length - 1 && text[i] == '/' && text[i + 1] == '*')
            {
                FlushBuffer(foreground);
                var start = i;
                i += 2;
                while (i < text.Length - 1 && !(text[i] == '*' && text[i + 1] == '/'))
                    i++;
                if (i < text.Length - 1) i += 2;
                inlines.Add(new Run(text[start..i]) { Foreground = comment });
                continue;
            }

            // String literals
            if (text[i] == '"' || text[i] == '\'' || text[i] == '`')
            {
                FlushBuffer(foreground);
                var quote = text[i];
                var start = i;
                i++;
                while (i < text.Length && text[i] != quote)
                {
                    if (text[i] == '\\' && i + 1 < text.Length)
                        i += 2;
                    else
                        i++;
                }
                if (i < text.Length) i++;
                inlines.Add(new Run(text[start..i]) { Foreground = stringLiteral });
                continue;
            }

            // Numbers
            if (char.IsDigit(text[i]))
            {
                FlushBuffer(foreground);
                var start = i;
                while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '.' || text[i] == '_'))
                    i++;
                inlines.Add(new Run(text[start..i]) { Foreground = number });
                continue;
            }

            // Identifiers
            if (char.IsLetter(text[i]) || text[i] == '_' || text[i] == '$')
            {
                FlushBuffer(foreground);
                var start = i;
                while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '_' || text[i] == '$'))
                    i++;
                var word = text[start..i];
                if (keywords.Contains(word))
                    inlines.Add(new Run(word) { Foreground = keyword });
                else if (char.IsUpper(word[0]))
                    inlines.Add(new Run(word) { Foreground = typeName });
                else
                    inlines.Add(new Run(word) { Foreground = foreground });
                continue;
            }

            sb.Append(text[i]);
            i++;
        }

        FlushBuffer(foreground);
    }

    private void HighlightCss(string text, InlineCollection inlines,
        IBrush foreground, IBrush keyword, IBrush stringLiteral, IBrush comment, IBrush number, IBrush typeName, IBrush methodName)
    {
        // Simplified CSS highlighting
        HighlightCStyle(text, inlines, foreground, keyword, stringLiteral, comment, number, typeName, methodName,
            new HashSet<string> { "important", "inherit", "initial", "unset", "none", "auto", "block", "inline", "flex", "grid" });
    }

    private void HighlightSql(string text, InlineCollection inlines,
        IBrush foreground, IBrush keyword, IBrush stringLiteral, IBrush comment, IBrush number, IBrush typeName, IBrush methodName)
    {
        var sqlKeywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            "select", "from", "where", "and", "or", "not", "in", "like", "between", "is", "null",
            "insert", "into", "values", "update", "set", "delete", "create", "table", "drop", "alter",
            "index", "view", "join", "inner", "left", "right", "outer", "on", "as", "order", "by",
            "group", "having", "limit", "offset", "union", "all", "distinct", "case", "when", "then",
            "else", "end", "exists", "primary", "key", "foreign", "references", "constraint", "default",
            "unique", "check", "asc", "desc", "count", "sum", "avg", "min", "max", "coalesce", "cast"
        };
        HighlightCStyle(text, inlines, foreground, keyword, stringLiteral, comment, number, typeName, methodName, sqlKeywords);
    }

    private void HighlightShell(string text, InlineCollection inlines,
        IBrush foreground, IBrush keyword, IBrush stringLiteral, IBrush comment, IBrush number, IBrush typeName, IBrush methodName)
    {
        var shKeywords = new HashSet<string> {
            "if", "then", "else", "elif", "fi", "for", "while", "do", "done", "case", "esac", "in",
            "function", "return", "local", "export", "source", "alias", "unalias", "set", "unset",
            "shift", "exit", "break", "continue", "echo", "read", "cd", "pwd", "ls", "cat", "grep",
            "sed", "awk", "find", "xargs", "test", "true", "false"
        };

        int i = 0;
        var sb = new StringBuilder();

        void FlushBuffer(IBrush brush)
        {
            if (sb.Length > 0)
            {
                inlines.Add(new Run(sb.ToString()) { Foreground = brush });
                sb.Clear();
            }
        }

        while (i < text.Length)
        {
            // Comment
            if (text[i] == '#')
            {
                FlushBuffer(foreground);
                var start = i;
                while (i < text.Length && text[i] != '\n')
                    i++;
                inlines.Add(new Run(text[start..i]) { Foreground = comment });
                continue;
            }

            // Strings
            if (text[i] == '"' || text[i] == '\'')
            {
                FlushBuffer(foreground);
                var quote = text[i];
                var start = i;
                i++;
                while (i < text.Length && text[i] != quote)
                {
                    if (quote == '"' && text[i] == '\\' && i + 1 < text.Length)
                        i += 2;
                    else
                        i++;
                }
                if (i < text.Length) i++;
                inlines.Add(new Run(text[start..i]) { Foreground = stringLiteral });
                continue;
            }

            // Variable
            if (text[i] == '$')
            {
                FlushBuffer(foreground);
                var start = i;
                i++;
                if (i < text.Length && text[i] == '{')
                {
                    while (i < text.Length && text[i] != '}')
                        i++;
                    if (i < text.Length) i++;
                }
                else
                {
                    while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '_'))
                        i++;
                }
                inlines.Add(new Run(text[start..i]) { Foreground = typeName });
                continue;
            }

            // Numbers
            if (char.IsDigit(text[i]))
            {
                FlushBuffer(foreground);
                var start = i;
                while (i < text.Length && char.IsDigit(text[i]))
                    i++;
                inlines.Add(new Run(text[start..i]) { Foreground = number });
                continue;
            }

            // Identifiers
            if (char.IsLetter(text[i]) || text[i] == '_')
            {
                FlushBuffer(foreground);
                var start = i;
                while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '_' || text[i] == '-'))
                    i++;
                var word = text[start..i];
                if (shKeywords.Contains(word))
                    inlines.Add(new Run(word) { Foreground = keyword });
                else
                    inlines.Add(new Run(word) { Foreground = foreground });
                continue;
            }

            sb.Append(text[i]);
            i++;
        }

        FlushBuffer(foreground);
    }

    private void HighlightGo(string text, InlineCollection inlines,
        IBrush foreground, IBrush keyword, IBrush stringLiteral, IBrush comment, IBrush number, IBrush typeName, IBrush methodName)
    {
        var goKeywords = new HashSet<string> {
            "break", "case", "chan", "const", "continue", "default", "defer", "else", "fallthrough",
            "for", "func", "go", "goto", "if", "import", "interface", "map", "package", "range",
            "return", "select", "struct", "switch", "type", "var", "true", "false", "nil", "iota",
            "append", "cap", "close", "complex", "copy", "delete", "imag", "len", "make", "new",
            "panic", "print", "println", "real", "recover"
        };
        HighlightCStyle(text, inlines, foreground, keyword, stringLiteral, comment, number, typeName, methodName, goKeywords);
    }

    private void HighlightRust(string text, InlineCollection inlines,
        IBrush foreground, IBrush keyword, IBrush stringLiteral, IBrush comment, IBrush number, IBrush typeName, IBrush methodName)
    {
        var rustKeywords = new HashSet<string> {
            "as", "async", "await", "break", "const", "continue", "crate", "dyn", "else", "enum",
            "extern", "false", "fn", "for", "if", "impl", "in", "let", "loop", "match", "mod",
            "move", "mut", "pub", "ref", "return", "self", "Self", "static", "struct", "super",
            "trait", "true", "type", "unsafe", "use", "where", "while", "abstract", "become",
            "box", "do", "final", "macro", "override", "priv", "typeof", "unsized", "virtual", "yield"
        };
        HighlightCStyle(text, inlines, foreground, keyword, stringLiteral, comment, number, typeName, methodName, rustKeywords);
    }

    private void HighlightJava(string text, InlineCollection inlines,
        IBrush foreground, IBrush keyword, IBrush stringLiteral, IBrush comment, IBrush number, IBrush typeName, IBrush methodName)
    {
        var javaKeywords = new HashSet<string> {
            "abstract", "assert", "boolean", "break", "byte", "case", "catch", "char", "class",
            "const", "continue", "default", "do", "double", "else", "enum", "extends", "false",
            "final", "finally", "float", "for", "goto", "if", "implements", "import", "instanceof",
            "int", "interface", "long", "native", "new", "null", "package", "private", "protected",
            "public", "return", "short", "static", "strictfp", "super", "switch", "synchronized",
            "this", "throw", "throws", "transient", "true", "try", "void", "volatile", "while",
            "var", "yield", "record", "sealed", "permits", "non-sealed"
        };
        HighlightCStyle(text, inlines, foreground, keyword, stringLiteral, comment, number, typeName, methodName, javaKeywords);
    }

    private void HighlightCpp(string text, InlineCollection inlines,
        IBrush foreground, IBrush keyword, IBrush stringLiteral, IBrush comment, IBrush number, IBrush typeName, IBrush methodName)
    {
        var cppKeywords = new HashSet<string> {
            "alignas", "alignof", "and", "and_eq", "asm", "auto", "bitand", "bitor", "bool", "break",
            "case", "catch", "char", "char8_t", "char16_t", "char32_t", "class", "compl", "concept",
            "const", "consteval", "constexpr", "constinit", "const_cast", "continue", "co_await",
            "co_return", "co_yield", "decltype", "default", "delete", "do", "double", "dynamic_cast",
            "else", "enum", "explicit", "export", "extern", "false", "float", "for", "friend", "goto",
            "if", "inline", "int", "long", "mutable", "namespace", "new", "noexcept", "not", "not_eq",
            "nullptr", "operator", "or", "or_eq", "private", "protected", "public", "register",
            "reinterpret_cast", "requires", "return", "short", "signed", "sizeof", "static",
            "static_assert", "static_cast", "struct", "switch", "template", "this", "thread_local",
            "throw", "true", "try", "typedef", "typeid", "typename", "union", "unsigned", "using",
            "virtual", "void", "volatile", "wchar_t", "while", "xor", "xor_eq", "include", "define",
            "ifdef", "ifndef", "endif", "pragma"
        };
        HighlightCStyle(text, inlines, foreground, keyword, stringLiteral, comment, number, typeName, methodName, cppKeywords);
    }

    private void HighlightPlainText(string text, InlineCollection inlines,
        IBrush foreground, IBrush keyword, IBrush stringLiteral, IBrush comment, IBrush number, IBrush typeName, IBrush methodName)
    {
        inlines.Add(new Run(text) { Foreground = foreground });
    }
}
