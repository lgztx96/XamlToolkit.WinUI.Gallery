using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Converters;

[SampleNumericOption("NumericValue", 0, 0, 10, 1, Title = "Number")]
public sealed partial class DoubleToVisibilityConverterExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((DoubleToVisibilityConverterExample)s).Bindings.StopTracking();
    }
}
