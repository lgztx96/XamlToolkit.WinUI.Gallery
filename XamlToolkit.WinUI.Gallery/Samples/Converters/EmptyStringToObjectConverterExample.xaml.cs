using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Converters;

[SampleTextOption("MyTextStringValue", "", Title = "Enter text to enable the button")]
public sealed partial class EmptyStringToObjectConverterExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((EmptyStringToObjectConverterExample)s).Bindings.StopTracking();
    }
}
