using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Converters;

[SampleTextOption("MyTextStringValue", "", Title = "Enter text to hide the TextBlock")]
public sealed partial class StringVisibilityConverterExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((StringVisibilityConverterExample)s).Bindings.StopTracking();
    }
}
