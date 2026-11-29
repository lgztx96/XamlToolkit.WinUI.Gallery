using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Converters;

[SampleBoolOption("MyBooleanValue", true, Title = "Toggle to show or hide the image")]
public sealed partial class BoolToVisibilityConverterExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((BoolToVisibilityConverterExample)s).Bindings.StopTracking();
    }
}
