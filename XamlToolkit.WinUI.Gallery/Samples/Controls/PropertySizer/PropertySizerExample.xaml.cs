using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

public sealed partial class PropertySizerExample : UserControl
{
    public PropertySizerExample()
    {
        InitializeComponent();
        Unloaded += PropertySizerExample_Unloaded;
    }

    private void PropertySizerExample_Unloaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        Bindings.StopTracking();
    }
}
