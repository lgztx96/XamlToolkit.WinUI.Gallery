using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace XamlToolkit.WinUI.Gallery.Diagnostics;

/// <summary>
/// Brushes for the trace window, kept in one place and cached.
/// </summary>
public static class ToolkitTraceVisuals
{
    private static readonly SolidColorBrush Alive = new(Color.FromArgb(0xFF, 0x6C, 0xCB, 0x5F));
    private static readonly SolidColorBrush Gone = new(Color.FromArgb(0xFF, 0x9E, 0x9E, 0x9E));

    public static Brush ListeningBrush => Alive;

    public static Brush IdleBrush => Gone;
}
