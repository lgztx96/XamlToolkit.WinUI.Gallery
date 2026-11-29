using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

public sealed partial class RibbonCustomExample : UserControl
{
    public RibbonCustomExample()
    {
        InitializeComponent();
        Unloaded += RibbonCustomExample_Unloaded;
    }

    private void RibbonCustomExample_Unloaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        ribbon.Items.Clear();
    }
}
