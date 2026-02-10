using System.Runtime.InteropServices;

namespace Workbench.Terminal.Interop;

internal static partial class LinuxPty
{
    [LibraryImport("libc", SetLastError = true)]
    internal static partial int forkpty(out int masterFd, IntPtr name, IntPtr termp, IntPtr winp);

    [LibraryImport("libc", SetLastError = true)]
    internal static partial int execvp(IntPtr file, IntPtr argv);

    [LibraryImport("libc", SetLastError = true)]
    internal static partial IntPtr read(int fd, IntPtr buf, IntPtr count);

    [LibraryImport("libc", SetLastError = true)]
    internal static partial IntPtr write(int fd, IntPtr buf, IntPtr count);

    [LibraryImport("libc", SetLastError = true)]
    internal static partial int close(int fd);

    [LibraryImport("libc", SetLastError = true)]
    internal static partial int ioctl(int fd, ulong request, ref WinSize ws);

    [LibraryImport("libc", SetLastError = true)]
    internal static partial int waitpid(int pid, out int status, int options);

    [LibraryImport("libc", SetLastError = true)]
    internal static partial int kill(int pid, int sig);

    internal const ulong TIOCSWINSZ = 0x5414;
    internal const int WNOHANG = 1;
    internal const int SIGTERM = 15;

    [StructLayout(LayoutKind.Sequential)]
    internal struct WinSize
    {
        public ushort ws_row;
        public ushort ws_col;
        public ushort ws_xpixel;
        public ushort ws_ypixel;
    }
}
