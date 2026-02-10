using System.Runtime.InteropServices;
using Workbench.Core.Interfaces;

namespace Workbench.Terminal;

public class ShellDetector : IShellDetector
{
    public string GetDefaultShell()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return Environment.GetEnvironmentVariable("COMSPEC") ?? "cmd.exe";
        }

        return Environment.GetEnvironmentVariable("SHELL") ?? "/bin/bash";
    }
}
