using Workbench.ViewModels;

namespace Workbench.ViewModels.Tests;

public class LanguageDetectorTests
{
    [Theory]
    [InlineData("file.cs", "C#")]
    [InlineData("file.js", "JavaScript")]
    [InlineData("file.ts", "TypeScript")]
    [InlineData("file.py", "Python")]
    [InlineData("file.java", "Java")]
    [InlineData("file.go", "Go")]
    [InlineData("file.rs", "Rust")]
    [InlineData("file.html", "HTML")]
    [InlineData("file.css", "CSS")]
    [InlineData("file.json", "JSON")]
    [InlineData("file.xml", "XML")]
    [InlineData("file.yaml", "YAML")]
    [InlineData("file.yml", "YAML")]
    [InlineData("file.md", "Markdown")]
    [InlineData("file.sql", "SQL")]
    [InlineData("file.sh", "Shell")]
    [InlineData("file.ps1", "PowerShell")]
    [InlineData("file.toml", "TOML")]
    [InlineData("file.cpp", "C++")]
    [InlineData("file.rb", "Ruby")]
    [InlineData("file.swift", "Swift")]
    [InlineData("file.dart", "Dart")]
    [InlineData("file.axaml", "XAML")]
    [InlineData("file.csproj", "XML")]
    [InlineData("file.unknown", "Plain Text")]
    [InlineData("noextension", "Plain Text")]
    public void DetectLanguage_ByExtension(string fileName, string expected)
    {
        Assert.Equal(expected, LanguageDetector.DetectLanguage(fileName));
    }

    [Theory]
    [InlineData("Dockerfile", "Dockerfile")]
    [InlineData("Makefile", "Makefile")]
    [InlineData(".gitignore", "Git")]
    [InlineData(".editorconfig", "EditorConfig")]
    public void DetectLanguage_ByFileName(string fileName, string expected)
    {
        Assert.Equal(expected, LanguageDetector.DetectLanguage(fileName));
    }
}
