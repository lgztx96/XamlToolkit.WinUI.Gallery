using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using XamlToolkit.WinUI.Controls;
using XamlToolkit.WinUI.Gallery.Helpers;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleChoiceOption("SelectionMode", "Single", "Multiple", Title = nameof(Segmented.SelectionMode))]
[SampleChoiceOption("OrientationMode", "Horizontal", "Vertical", Title = nameof(Segmented.Orientation))]
public sealed partial class SegmentedStylesExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += SegmentedStylesExample_Unloaded;
    }

    private void SegmentedStylesExample_Unloaded(object sender, RoutedEventArgs e)
    {
        Bindings.StopTracking();
        ToolTipHelper.ClearToolTips(segmented);
    }

    public static ListViewSelectionMode ConvertStringToSelectionMode(string selectionMode) => selectionMode switch
    {
        "Single" => ListViewSelectionMode.Single,
        "Multiple" => ListViewSelectionMode.Multiple,
        _ => throw new System.NotImplementedException(),
    };

    public static Orientation ConvertStringToOrientation(string orientation) => orientation switch
    {
        "Horizontal" => Orientation.Horizontal,
        "Vertical" => Orientation.Vertical,
        _ => throw new System.NotImplementedException(),
    };
}
