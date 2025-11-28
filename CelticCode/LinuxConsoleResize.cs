namespace CelticCode;

using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

#pragma warning disable SYSLIB1054

public static partial class LinuxConsoleResize
{
    public static event Action? Resized;
    private delegate void SignalHandler(int signal);
    private static SignalHandler? HandlerDelegate;

    private const int SIGWINCH = 28;

    private const int SA_RESTART = 0x10000000;

    [DllImport("libc", SetLastError = true)]
    private static extern int sigaction(int signum, ref SigAction action, IntPtr oldAction);

#pragma warning disable CS0649
    private struct Winsize
    {
        public ushort Row;
        public ushort Col;
        public ushort XPixel;
        public ushort YPixel;
    }
#pragma warning restore CS0649

    [DllImport("libc")]
    private static extern int ioctl(int fd, ulong request, out Winsize win);

    [StructLayout(LayoutKind.Sequential)]
    private struct SigAction
    {
        public IntPtr Sa_handler;
        public int Sa_flags;
        public IntPtr Sa_restorer;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public long[] Sa_mask;
    }

    public static void StartWatching()
    {
        HandlerDelegate = new SignalHandler(HandleSigWinch);
        IntPtr handlerPtr = Marshal.GetFunctionPointerForDelegate(HandlerDelegate);

        SigAction action = new()
        {
            Sa_handler = handlerPtr,
            Sa_flags = SA_RESTART,
            Sa_mask = new long[16]
        };

        int result = sigaction(SIGWINCH, ref action, IntPtr.Zero);
        if (result != 0)
        {
            Console.WriteLine($"Error setting SIGWINCH handler. Error code: {Marshal.GetLastWin32Error()}");
        }

        Resized?.Invoke();
    }

    private static void HandleSigWinch(int signal)
    {
        if (signal == SIGWINCH)
        {
            _ = ThreadPool.QueueUserWorkItem(static _ =>
            {
                Process.Start(new ProcessStartInfo("stty", "size") { RedirectStandardOutput = true })!.WaitForExit();

                Resized?.Invoke();
            });
        }
    }
}
