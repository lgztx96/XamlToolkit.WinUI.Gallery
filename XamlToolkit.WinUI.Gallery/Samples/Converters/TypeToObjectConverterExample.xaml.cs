using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using XamlToolkit.WinUI.Converters;

namespace XamlToolkit.WinUI.Gallery.Samples.Converters;

public sealed partial class TypeToObjectConverterExample : UserControl
{
    public TypeToObjectConverterExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((TypeToObjectConverterExample)s).Bindings.StopTracking();
    }
}
