using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Converters;

public sealed partial class ColorToDisplayNameConverterExample : UserControl
{
    public ColorToDisplayNameConverterExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((ColorToDisplayNameConverterExample)s).Bindings.StopTracking();
    }
}
