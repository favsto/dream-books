using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using DreamBooks.Core.Layout;

namespace DreamBooks.App.Services;

/// <summary>The visible work area (screen minus taskbar) of the monitor a window is on, in DIPs (UI-01).</summary>
internal static class ScreenWorkArea
{
    private const uint MonitorDefaultToNearest = 2;

    /// <summary>Moves and shrinks a normal-state window so that all of it is on screen. Does nothing without a handle.</summary>
    public static void FitWindow(Window window)
    {
        ArgumentNullException.ThrowIfNull(window);
        if (window.WindowState != WindowState.Normal || new WindowInteropHelper(window).Handle == IntPtr.Zero)
        {
            return;
        }

        if (Of(window) is not { } area)
        {
            return;
        }

        var left = double.IsNaN(window.Left) ? area.Left : window.Left;
        var top = double.IsNaN(window.Top) ? area.Top : window.Top;
        var fitted = WindowFit.Fit(new WindowRect(left, top, window.Width, window.Height), area);
        window.Left = fitted.Left;
        window.Top = fitted.Top;
        window.Width = fitted.Width;
        window.Height = fitted.Height;
    }

    private static WindowRect? Of(Window window)
    {
        var handle = new WindowInteropHelper(window).Handle;
        var monitor = MonitorFromWindow(handle, MonitorDefaultToNearest);
        var info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        if (monitor == IntPtr.Zero || !GetMonitorInfo(monitor, ref info))
        {
            return null;
        }

        var dpi = VisualTreeHelper.GetDpi(window);
        var work = info.Work;
        return new WindowRect(
            work.Left / dpi.DpiScaleX,
            work.Top / dpi.DpiScaleY,
            (work.Right - work.Left) / dpi.DpiScaleX,
            (work.Bottom - work.Top) / dpi.DpiScaleY);
    }

    [DllImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint flags);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MonitorInfo
    {
        public int Size;
        public NativeRect Monitor;
        public NativeRect Work;
        public uint Flags;
    }
}
