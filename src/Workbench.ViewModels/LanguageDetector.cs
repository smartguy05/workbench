namespace Workbench.ViewModels;

public static class LanguageDetector
{
    private static readonly Dictionary<string, string> ExtensionMap = new(StringComparer.OrdinalIgnoreCase)
    {
        // C family
        { ".c", "C" }, { ".h", "C" },
        { ".cpp", "C++" }, { ".hpp", "C++" }, { ".cc", "C++" }, { ".cxx", "C++" },
        { ".cs", "C#" }, { ".csx", "C#" },
        // Java / JVM
        { ".java", "Java" }, { ".kt", "Kotlin" }, { ".kts", "Kotlin" },
        { ".scala", "Scala" }, { ".groovy", "Groovy" }, { ".gradle", "Groovy" },
        // .NET
        { ".fs", "F#" }, { ".fsx", "F#" }, { ".vb", "Visual Basic" },
        // Web
        { ".js", "JavaScript" }, { ".mjs", "JavaScript" }, { ".cjs", "JavaScript" },
        { ".jsx", "JavaScript (React)" },
        { ".ts", "TypeScript" }, { ".mts", "TypeScript" },
        { ".tsx", "TypeScript (React)" },
        { ".html", "HTML" }, { ".htm", "HTML" },
        { ".css", "CSS" }, { ".scss", "SCSS" }, { ".sass", "Sass" }, { ".less", "Less" },
        { ".vue", "Vue" }, { ".svelte", "Svelte" },
        // Scripting
        { ".py", "Python" }, { ".pyw", "Python" }, { ".pyi", "Python" },
        { ".rb", "Ruby" }, { ".rake", "Ruby" },
        { ".php", "PHP" },
        { ".lua", "Lua" },
        { ".pl", "Perl" }, { ".pm", "Perl" },
        { ".r", "R" },
        // Shell
        { ".sh", "Shell" }, { ".bash", "Shell" }, { ".zsh", "Shell" },
        { ".ps1", "PowerShell" }, { ".psm1", "PowerShell" }, { ".psd1", "PowerShell" },
        { ".bat", "Batch" }, { ".cmd", "Batch" },
        // Systems
        { ".go", "Go" },
        { ".rs", "Rust" },
        { ".swift", "Swift" },
        { ".dart", "Dart" },
        { ".ex", "Elixir" }, { ".exs", "Elixir" },
        { ".erl", "Erlang" },
        { ".hs", "Haskell" },
        { ".clj", "Clojure" }, { ".cljs", "Clojure" },
        { ".ml", "OCaml" }, { ".mli", "OCaml" },
        { ".zig", "Zig" },
        { ".nim", "Nim" },
        // Data / Config
        { ".json", "JSON" }, { ".jsonc", "JSON" },
        { ".xml", "XML" }, { ".xsl", "XML" }, { ".xslt", "XML" },
        { ".yaml", "YAML" }, { ".yml", "YAML" },
        { ".toml", "TOML" },
        { ".ini", "INI" }, { ".cfg", "INI" },
        { ".env", "Environment" },
        { ".csv", "CSV" },
        // Markup / Docs
        { ".md", "Markdown" }, { ".mdx", "Markdown" },
        { ".tex", "LaTeX" }, { ".latex", "LaTeX" },
        { ".rst", "reStructuredText" },
        // Database
        { ".sql", "SQL" },
        // DevOps / Containers
        { ".dockerfile", "Dockerfile" },
        { ".tf", "Terraform" }, { ".tfvars", "Terraform" },
        { ".hcl", "HCL" },
        // Other
        { ".proto", "Protocol Buffers" },
        { ".graphql", "GraphQL" }, { ".gql", "GraphQL" },
        { ".asm", "Assembly" }, { ".s", "Assembly" },
        { ".diff", "Diff" }, { ".patch", "Diff" },
        { ".gitignore", "Git" },
        { ".editorconfig", "EditorConfig" },
        { ".axaml", "XAML" }, { ".xaml", "XAML" },
        { ".csproj", "XML" }, { ".fsproj", "XML" }, { ".vbproj", "XML" },
        { ".sln", "Solution" },
        { ".props", "XML" }, { ".targets", "XML" },
    };

    private static readonly Dictionary<string, string> FileNameMap = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Dockerfile", "Dockerfile" },
        { "Makefile", "Makefile" },
        { "CMakeLists.txt", "CMake" },
        { ".gitignore", "Git" },
        { ".gitattributes", "Git" },
        { ".editorconfig", "EditorConfig" },
        { "Jenkinsfile", "Groovy" },
        { "Vagrantfile", "Ruby" },
    };

    public static string DetectLanguage(string filePath)
    {
        var fileName = Path.GetFileName(filePath);

        if (FileNameMap.TryGetValue(fileName, out var langByName))
            return langByName;

        var ext = Path.GetExtension(filePath);
        if (!string.IsNullOrEmpty(ext) && ExtensionMap.TryGetValue(ext, out var langByExt))
            return langByExt;

        return "Plain Text";
    }
}
