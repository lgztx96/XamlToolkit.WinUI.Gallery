using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using WinRT;

namespace XamlToolkit.WinUI.Gallery.Helpers;

/// <summary>
/// Clears the tooltips a sample set in XAML. The framework materialises a tooltip and registers
/// input and focus hooks around the element behind it, which keeps the sample alive until the value
/// is cleared — so the samples that use tooltips call this from their Unloaded handler.
/// </summary>
internal static class ToolTipHelper
{
    [DynamicWindowsRuntimeCast(typeof(FrameworkElement))]
    public static void ClearToolTips(DependencyObject root)
    {
        var count = VisualTreeHelper.GetChildrenCount(root);

        for (var i = 0; i < count; i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);

            if (child is FrameworkElement element)
            {
                element.ClearValue(ToolTipService.ToolTipProperty);
            }

            ClearToolTips(child);
        }
    }
}
