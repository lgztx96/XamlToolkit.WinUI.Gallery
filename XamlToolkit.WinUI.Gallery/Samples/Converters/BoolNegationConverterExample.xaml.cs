using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Converters;

[SampleBoolOption("MyBooleanValue", true, Title = "Original value")]
public sealed partial class BoolNegationConverterExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((BoolNegationConverterExample)s).Bindings.StopTracking();
    }
}
