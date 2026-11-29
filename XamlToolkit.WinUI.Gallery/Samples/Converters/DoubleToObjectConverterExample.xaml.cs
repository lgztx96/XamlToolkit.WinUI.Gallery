using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Converters;

[SampleNumericOption("NumericValue", 0, 0, 10, 1, Title = "Number")]
public sealed partial class DoubleToObjectConverterExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((DoubleToObjectConverterExample)s).Bindings.StopTracking();
    }
}
