using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Converters;

[SampleBoolOption("MyBooleanValue", false, Title = "Toggle to change colors")]
public sealed partial class BoolToObjectConverterExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((BoolToObjectConverterExample)s).Bindings.StopTracking();
    }
}
