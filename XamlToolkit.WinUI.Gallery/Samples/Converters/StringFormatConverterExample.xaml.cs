using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Converters;

[SampleBoolOption("MyBooleanValue", true, Title = "Is loading")]
[SampleNumericOption("MyDoubleValue", 1, 0, 10, 0.25, Title = "Number of pixels")]
public sealed partial class StringFormatConverterExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((StringFormatConverterExample)s).Bindings.StopTracking();
    }
}
