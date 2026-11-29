using Microsoft.UI;
using Microsoft.UI.Xaml;
using Windows.UI;

namespace XamlToolkit.WinUI.Gallery.Helpers;

/// <summary>
/// Colours the AppWindow caption buttons, which do not follow a theme that is set on an element
/// while the app is running.
/// </summary>
internal static class TitleBarHelper
{
    /// <summary>
    /// Takes the window's effective theme (its root element's <c>ActualTheme</c>), not the requested
    /// one: an <c>ElementTheme.Default</c> window has to be coloured like the system it follows.
    /// </summary>
    public static void ApplySystemThemeToCaptionButtons(Window window, ElementTheme currentTheme)
    {
        if (window.AppWindow != null)
        {
            var foregroundColor = currentTheme == ElementTheme.Dark ? Colors.White : Colors.Black;

            window.AppWindow.TitleBar.ButtonForegroundColor = foregroundColor;
            window.AppWindow.TitleBar.ButtonHoverForegroundColor = foregroundColor;

            var backgroundHoverColor = currentTheme == ElementTheme.Dark
                ? Color.FromArgb(24, 255, 255, 255)
                : Color.FromArgb(24, 0, 0, 0);

            window.AppWindow.TitleBar.ButtonHoverBackgroundColor = backgroundHoverColor;
        }
    }
}
