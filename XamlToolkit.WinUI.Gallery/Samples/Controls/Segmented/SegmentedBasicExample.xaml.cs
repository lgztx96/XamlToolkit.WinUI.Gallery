using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using XamlToolkit.WinUI.Controls;
using XamlToolkit.WinUI.Gallery.Helpers;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleChoiceOption("SelectionMode", "Single", "Multiple", Title = nameof(Segmented.SelectionMode))]
[SampleChoiceOption("Alignment", "Left", "Center", "Right", "Stretch", Title = nameof(Segmented.HorizontalAlignment))]
[SampleChoiceOption("OrientationMode", "Horizontal", "Vertical", Title = nameof(Segmented.Orientation))]
public sealed partial class SegmentedBasicExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += SegmentedBasicExample_Unloaded;
    }

    private void SegmentedBasicExample_Unloaded(object sender, RoutedEventArgs e)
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

    public static HorizontalAlignment ConvertStringToHorizontalAlignment(string alignment) => alignment switch
    {
        "Left" => HorizontalAlignment.Left,
        "Center" => HorizontalAlignment.Center,
        "Right" => HorizontalAlignment.Right,
        "Stretch" => HorizontalAlignment.Stretch,
        _ => throw new System.NotImplementedException(),
    };

    public static Orientation ConvertStringToOrientation(string orientation) => orientation switch
    {
        "Horizontal" => Orientation.Horizontal,
        "Vertical" => Orientation.Vertical,
        _ => throw new System.NotImplementedException(),
    };
}
