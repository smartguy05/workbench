using System.Runtime.InteropServices;
using Workbench.Core.Interfaces;

namespace Workbench.Terminal;

public static class TerminalServiceFactory
{
    public static ITerminalService Create()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return new WindowsTerminalService();
        }

        return new LinuxTerminalService();
    }
}
