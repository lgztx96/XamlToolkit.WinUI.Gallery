using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

public sealed partial class SwitchConverterBrushExample : UserControl
{
    public SwitchConverterBrushExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((SwitchConverterBrushExample)s).Bindings.StopTracking();
    }
}
