using System.Text.RegularExpressions;

namespace Workbench.Services;

public static class GlobMatcher
{
    public static bool IsMatch(string fileName, string globPattern)
    {
        var regex = GlobToRegex(globPattern);
        return Regex.IsMatch(fileName, regex, RegexOptions.IgnoreCase);
    }

    public static string GlobToRegex(string glob)
    {
        var regex = "^";
        var i = 0;
        while (i < glob.Length)
        {
            var c = glob[i];
            switch (c)
            {
                case '*':
                    if (i + 1 < glob.Length && glob[i + 1] == '*')
                    {
                        regex += ".*";
                        i += 2;
                        if (i < glob.Length && (glob[i] == '/' || glob[i] == '\\'))
                            i++;
                        continue;
                    }
                    regex += "[^/\\\\]*";
                    break;
                case '?':
                    regex += "[^/\\\\]";
                    break;
                case '.':
                    regex += "\\.";
                    break;
                case '{':
                    regex += "(";
                    break;
                case '}':
                    regex += ")";
                    break;
                case ',':
                    regex += "|";
                    break;
                case '\\':
                    if (i + 1 < glob.Length)
                    {
                        regex += Regex.Escape(glob[i + 1].ToString());
                        i++;
                    }
                    break;
                default:
                    regex += Regex.Escape(c.ToString());
                    break;
            }
            i++;
        }
        regex += "$";
        return regex;
    }
}
