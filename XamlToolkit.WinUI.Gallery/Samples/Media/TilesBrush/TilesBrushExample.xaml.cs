using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Media;

public sealed partial class TilesBrushExample : UserControl
{
    public TilesBrushExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((TilesBrushExample)s).Bindings.StopTracking();
    }
}
