using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Windows.Win32;
using Windows.Win32.Foundation;

namespace Hexus.Daemon.Interop;

[SupportedOSPlatform("windows")]
internal class Win32
{
    public unsafe static int CtrlEventHelperMain(string ctrlEventStr, string pidStr)
    {
        if (!uint.TryParse(ctrlEventStr, out var ctrlEvent) || !uint.TryParse(pidStr, out var pid))
        {
            Console.Error.Write($"Invalid arguments: {ctrlEventStr}, {pidStr}");
            return 1;
        }

        if (!PInvoke.FreeConsole())
        {
            Console.Error.Write($"FreeConsole failed: {Marshal.GetLastPInvokeError()}");
            return 1;
        }

        if (!PInvoke.AttachConsole(pid))
        {
            Console.Error.Write($"AttachConsole failed: {Marshal.GetLastPInvokeError()}");
            return 1;
        }

        if (!PInvoke.SetConsoleCtrlHandler(&CtrlEventHandler, true))
        {
            Console.Error.Write($"SetConsoleCtrlHandler failed: {Marshal.GetLastPInvokeError()}");
            return 1;
        }

        if (!PInvoke.GenerateConsoleCtrlEvent(ctrlEvent, 0))
        {
            Console.Error.Write($"GenerateConsoleCtrlEvent failed: {Marshal.GetLastPInvokeError()}");
            return 1;
        }

        return 0;
    }

    // The signal will reach ourself too, so we need to ignore it.
    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvStdcall) })]
    private static BOOL CtrlEventHandler(uint _ctrlType) => true;
}

internal enum WindowsCtrlEvent : uint
{
    /// <summary>
    /// Ctrl+C signal, typically used to interrupt a process.
    /// </summary>
    CtrlC = PInvoke.CTRL_C_EVENT,
    /// <summary>
    /// Ctrl+Break signal, typically used to break a process.
    /// </summary>
    CtrlBreak = PInvoke.CTRL_BREAK_EVENT,
}
