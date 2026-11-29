using System;
using System.Runtime.InteropServices;

namespace XamlToolkit.WinUI.Gallery.Helpers;

internal static partial class NativeMethods
{
    private const int APPMODEL_ERROR_NO_PACKAGE = 15700;

    [LibraryImport("kernel32.dll")]
    private static partial int GetCurrentPackageFullName(ref uint packageFullNameLength, IntPtr packageFullName);

    [LibraryImport("user32.dll")]
    private static partial uint GetDpiForWindow(IntPtr hwnd);

    /// <summary>
    /// DPI scale of a window (1.0 at 96 dpi). <c>AppWindow.Resize</c> takes raw pixels while XAML
    /// lays out in DIPs, so a deliberately sized window has to scale by this.
    /// </summary>
    internal static double GetWindowScale(IntPtr hwnd) => GetDpiForWindow(hwnd) / 96.0;

    /// <summary>
    /// Whether the app is running inside an MSIX package. Unpackaged apps fail
    /// <c>GetCurrentPackageFullName</c> with <c>APPMODEL_ERROR_NO_PACKAGE</c>.
    /// </summary>
    internal static bool IsAppPackaged { get; } = GetPackageFullNameResult() != APPMODEL_ERROR_NO_PACKAGE;

    private static int GetPackageFullNameResult()
    {
        uint length = 0;
        return GetCurrentPackageFullName(ref length, IntPtr.Zero);
    }
}
