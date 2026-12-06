using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace XamlToolkit.WinUI.Trace.Diagnostics;

/// <summary>
/// Brushes for the trace window, kept in one place and cached.
/// </summary>
public static class ToolkitTraceVisuals
{
    private static readonly SolidColorBrush Alive = new(Color.FromArgb(0xFF, 0x6C, 0xCB, 0x5F));
    private static readonly SolidColorBrush Gone = new(Color.FromArgb(0xFF, 0x9E, 0x9E, 0x9E));

    // Delta colors: growth is what a leak investigation looks for, so it gets the warning color.
    private static readonly SolidColorBrush Increase = new(Color.FromArgb(0xFF, 0xE8, 0x6B, 0x6B));
    private static readonly SolidColorBrush Decrease = new(Color.FromArgb(0xFF, 0x6C, 0xCB, 0x5F));
    private static readonly SolidColorBrush Neutral = new(Color.FromArgb(0xFF, 0x9E, 0x9E, 0x9E));

    public static Brush ListeningBrush => Alive;

    public static Brush IdleBrush => Gone;

    public static Brush IncreaseBrush => Increase;

    public static Brush DecreaseBrush => Decrease;

    public static Brush NeutralBrush => Neutral;
}