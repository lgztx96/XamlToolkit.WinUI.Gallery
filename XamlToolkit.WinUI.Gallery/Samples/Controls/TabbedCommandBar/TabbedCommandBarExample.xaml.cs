using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Linq;
using XamlToolkit.WinUI.Controls;
using XamlToolkit.WinUI.Gallery.Helpers;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleBoolOption("ContextualItem", true, Title = nameof(TabbedCommandBarItem.IsContextual))]
public sealed partial class TabbedCommandBarExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += TabbedCommandBarExample_Unloaded;
    }

    private void TabbedCommandBarExample_Unloaded(object sender, RoutedEventArgs e)
    {
        Bindings.StopTracking();

        foreach (var item in tabbedCommandBar.MenuItems.OfType<TabbedCommandBarItem>())
        {
            ToolTipHelper.ClearToolTips(item);
        }
    }
}
