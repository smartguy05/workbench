// Minimal ConPTY test - run with: dotnet script tests/ConPtyTest.cs
// or compile and run as standalone
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.Win32.SafeHandles;

Console.WriteLine("=== ConPTY Standalone Test ===");

// P/Invoke declarations
const uint PROC_THREAD_ATTRIBUTE_PSEUDOCONSOLE = 0x00020016;
const uint EXTENDED_STARTUPINFO_PRESENT = 0x00080000;

[DllImport("kernel32.dll", SetLastError = true)]
static extern int CreatePseudoConsole(COORD size, SafeFileHandle hInput, SafeFileHandle hOutput, uint dwFlags, out IntPtr phPC);

[DllImport("kernel32.dll", SetLastError = true)]
static extern void ClosePseudoConsole(IntPtr hPC);

[DllImport("kernel32.dll", SetLastError = true)]
static extern bool InitializeProcThreadAttributeList(IntPtr lpAttributeList, int dwAttributeCount, int dwFlags, ref IntPtr lpSize);

[DllImport("kernel32.dll", SetLastError = true)]
static extern bool UpdateProcThreadAttribute(IntPtr lpAttributeList, uint dwFlags, IntPtr attribute, IntPtr lpValue, IntPtr cbSize, IntPtr lpPreviousValue, IntPtr lpReturnSize);

[DllImport("kernel32.dll", SetLastError = true)]
static extern bool DeleteProcThreadAttributeList(IntPtr lpAttributeList);

[DllImport("kernel32.dll", SetLastError = true)]
static extern bool CreatePipe(out SafeFileHandle hReadPipe, out SafeFileHandle hWritePipe, IntPtr lpPipeAttributes, int nSize);

[DllImport("kernel32.dll", SetLastError = true)]
static extern bool CloseHandle(IntPtr hObject);

[DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
static extern bool CreateProcessW(
    string? lpApplicationName, StringBuilder? lpCommandLine,
    IntPtr lpProcessAttributes, IntPtr lpThreadAttributes,
    bool bInheritHandles, uint dwCreationFlags,
    IntPtr lpEnvironment, string? lpCurrentDirectory,
    ref STARTUPINFOEX lpStartupInfo, out PROCESS_INFORMATION lpProcessInformation);

// Create pipes
CreatePipe(out var inputReadSide, out var inputWriteSide, IntPtr.Zero, 0);
CreatePipe(out var outputReadSide, out var outputWriteSide, IntPtr.Zero, 0);
Console.WriteLine("Pipes created");

// Create pseudo console
var size = new COORD(86, 16);
var result = CreatePseudoConsole(size, inputReadSide, outputWriteSide, 0, out var hPC);
Console.WriteLine($"CreatePseudoConsole result: 0x{result:X8}, handle: 0x{hPC:X}");
if (result != 0) { Console.WriteLine("FAILED!"); return; }

// Don't close pipe handles - keep them alive
// inputReadSide.Dispose();
// outputWriteSide.Dispose();

// Initialize proc thread attribute list
var lpSize = IntPtr.Zero;
InitializeProcThreadAttributeList(IntPtr.Zero, 1, 0, ref lpSize);
var attributeList = Marshal.AllocHGlobal(lpSize.ToInt32());

if (!InitializeProcThreadAttributeList(attributeList, 1, 0, ref lpSize))
{
    Console.WriteLine($"InitializeProcThreadAttributeList failed: {Marshal.GetLastWin32Error()}");
    return;
}

if (!UpdateProcThreadAttribute(attributeList, 0,
    (IntPtr)PROC_THREAD_ATTRIBUTE_PSEUDOCONSOLE, hPC,
    (IntPtr)IntPtr.Size, IntPtr.Zero, IntPtr.Zero))
{
    Console.WriteLine($"UpdateProcThreadAttribute failed: {Marshal.GetLastWin32Error()}");
    return;
}

var startupInfo = new STARTUPINFOEX();
startupInfo.StartupInfo.cb = Marshal.SizeOf<STARTUPINFOEX>();
startupInfo.lpAttributeList = attributeList;

var commandLine = new StringBuilder(@"C:\WINDOWS\system32\cmd.exe");
Console.WriteLine($"Creating process: {commandLine}");

if (!CreateProcessW(null, commandLine,
    IntPtr.Zero, IntPtr.Zero, false, EXTENDED_STARTUPINFO_PRESENT | 0x200 /*CREATE_NEW_PROCESS_GROUP*/,
    IntPtr.Zero, @"C:\Users\AnthonyJames",
    ref startupInfo, out var processInfo))
{
    Console.WriteLine($"CreateProcessW failed: {Marshal.GetLastWin32Error()}");
    return;
}

Console.WriteLine($"Process created: PID={processInfo.dwProcessId}");
CloseHandle(processInfo.hThread);

DeleteProcThreadAttributeList(attributeList);
Marshal.FreeHGlobal(attributeList);

// Create streams
var inputStream = new FileStream(inputWriteSide, FileAccess.Write);
var outputStream = new FileStream(outputReadSide, FileAccess.Read);

// Read output in background thread
var readThread = new Thread(() =>
{
    var buffer = new byte[4096];
    int totalBytes = 0;
    int chunks = 0;
    try
    {
        while (true)
        {
            var bytesRead = outputStream.Read(buffer, 0, buffer.Length);
            if (bytesRead <= 0) break;
            chunks++;
            totalBytes += bytesRead;
            var hex = BitConverter.ToString(buffer, 0, Math.Min(bytesRead, 40));
            var text = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine($"  Read chunk #{chunks}: {bytesRead} bytes (total {totalBytes})");
            Console.WriteLine($"    Hex: {hex}");
            // Show printable chars
            var printable = new string(text.Where(c => c >= 0x20 && c < 0x7F).ToArray());
            if (printable.Length > 0)
                Console.WriteLine($"    Text: {printable}");
        }
        Console.WriteLine("  ReadOutput: loop exited normally (Read returned 0)");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  ReadOutput exception: {ex.GetType().Name}: {ex.Message}");
    }
}) { IsBackground = true, Name = "PTY-Read" };
readThread.Start();

// Check process status
var process = Process.GetProcessById(processInfo.dwProcessId);
Console.WriteLine($"Process HasExited={process.HasExited}");

// Wait a bit then send CR
Thread.Sleep(500);
Console.WriteLine($"\nAfter 500ms: HasExited={process.HasExited}");

if (!process.HasExited)
{
    Console.Write("Sending CR... ");
    inputStream.Write(new byte[] { 0x0D }, 0, 1);
    inputStream.Flush();
    Console.WriteLine("done");
}

// Wait for output
Thread.Sleep(2000);
Console.WriteLine($"\nAfter 2.5s: HasExited={process.HasExited}");
if (process.HasExited)
    Console.WriteLine($"ExitCode: {process.ExitCode}");

// Send "dir\r"
if (!process.HasExited)
{
    Console.Write("Sending 'dir\\r'... ");
    var dirCmd = Encoding.UTF8.GetBytes("dir\r");
    inputStream.Write(dirCmd, 0, dirCmd.Length);
    inputStream.Flush();
    Console.WriteLine("done");
    Thread.Sleep(2000);
}

Console.WriteLine($"\nFinal: HasExited={process.HasExited}");
if (process.HasExited)
    Console.WriteLine($"ExitCode: {process.ExitCode}");

// Cleanup
CloseHandle(processInfo.hProcess);
ClosePseudoConsole(hPC);

Console.WriteLine("\n=== Test Complete ===");

[StructLayout(LayoutKind.Sequential)]
struct COORD { public short X, Y; public COORD(short x, short y) { X = x; Y = y; } }

[StructLayout(LayoutKind.Sequential)]
struct STARTUPINFO
{
    public int cb; public IntPtr lpReserved; public IntPtr lpDesktop; public IntPtr lpTitle;
    public int dwX, dwY, dwXSize, dwYSize, dwXCountChars, dwYCountChars, dwFillAttribute, dwFlags;
    public short wShowWindow, cbReserved2; public IntPtr lpReserved2;
    public IntPtr hStdInput, hStdOutput, hStdError;
}

[StructLayout(LayoutKind.Sequential)]
struct STARTUPINFOEX { public STARTUPINFO StartupInfo; public IntPtr lpAttributeList; }

[StructLayout(LayoutKind.Sequential)]
struct PROCESS_INFORMATION { public IntPtr hProcess, hThread; public int dwProcessId, dwThreadId; }
