using Microsoft.UI;
using Microsoft.UI.Xaml.Controls;
using Windows.UI;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleChoiceOption("ForegroundColor", "White", "Black", "Red", "Green", "Blue", "Yellow", Title = "Foreground color")]
[SampleChoiceOption("BackgroundColor", "Black", "White", "Red", "Green", "Blue", "Yellow", Title = "Background color")]
[SampleNumericOption("MinRatio", 3, 1, 21, 0.1, Title = "Minimum ratio")]
public sealed partial class SolidColorBrushContrastExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((SolidColorBrushContrastExample)s).Bindings.StopTracking();
    }

    private Color ConvertStringToColor(string name) => name switch
    {
        "White" => Colors.White,
        "Black" => Colors.Black,
        "Red" => Colors.Red,
        "Green" => Colors.Green,
        "Blue" => Colors.Blue,
        "Yellow" => Colors.Yellow,
        _ => Colors.White,
    };
}
