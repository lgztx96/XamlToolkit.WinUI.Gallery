using Microsoft.UI.Xaml.Controls;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleNumericOption("Columns", 0, 0, 6, 1, ShowAsNumberBox = true, Title = nameof(UniformGrid.Columns))]
[SampleNumericOption("Rows", 0, 0, 6, 1, ShowAsNumberBox = true, Title = nameof(UniformGrid.Rows))]
[SampleChoiceOption("OrientationMode", "Horizontal", "Vertical", Title = nameof(UniformGrid.Orientation))]
public sealed partial class UniformGridExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((UniformGridExample)s).Bindings.StopTracking();
    }
}
