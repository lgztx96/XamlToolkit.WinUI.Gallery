using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using XamlToolkit.Labs.WinUI;
using WrapPanelItemsStretch = XamlToolkit.Labs.WinUI.WrapPanelItemsStretch;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleChoiceOption("LayoutOrientation", "Horizontal", "Vertical", Title = nameof(WrapPanel2.Orientation))]
[SampleChoiceOption("LayoutHorizontalAlignment", "Left", "Center", "Right", "Stretch", Title = nameof(WrapPanel2.HorizontalAlignment))]
[SampleChoiceOption("LayoutVerticalAlignment", "Top", "Center", "Bottom", "Stretch", Title = nameof(WrapPanel2.VerticalAlignment))]
[SampleNumericOption("ItemSpacing", 8, 0, 16, Title = nameof(WrapPanel2.ItemSpacing))]
[SampleNumericOption("LineSpacing", 2, 0, 16, Title = nameof(WrapPanel2.LineSpacing))]
[SampleChoiceOption("LayoutItemsJustification", "Automatic", "Start", "Center", "End", "SpaceAround", "SpaceBetween", "SpaceEvenly", Title = nameof(WrapPanel2.ItemsJustification))]
[SampleChoiceOption("LayoutItemsStretch", "None", "First", "Last", "Equal", "Proportional", Title = nameof(WrapPanel2.ItemsStretch))]
public sealed partial class WrapPanel2MegaExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((WrapPanel2MegaExample)s).Bindings.StopTracking();

        // LayoutLength can't be set in XAML (attached property conversion bug); set it in code-behind.
        WrapPanel2.SetLayoutLength(Item2StarA, new GridLength(2, GridUnitType.Star));
        WrapPanel2.SetLayoutLength(ItemAutoA, GridLength.Auto);
        WrapPanel2.SetLayoutLength(Item400pxA, new GridLength(400, GridUnitType.Pixel));
        WrapPanel2.SetLayoutLength(Item1StarA, new GridLength(1, GridUnitType.Star));
        WrapPanel2.SetLayoutLength(Item200px, new GridLength(200, GridUnitType.Pixel));
        WrapPanel2.SetLayoutLength(Item300px, new GridLength(300, GridUnitType.Pixel));
        WrapPanel2.SetLayoutLength(Item600px, new GridLength(600, GridUnitType.Pixel));
        WrapPanel2.SetLayoutLength(Item2StarB, new GridLength(2, GridUnitType.Star));
        WrapPanel2.SetLayoutLength(Item1Point5Star, new GridLength(1.5, GridUnitType.Star));
        WrapPanel2.SetLayoutLength(ItemAutoLong, GridLength.Auto);
        WrapPanel2.SetLayoutLength(Item400pxB, new GridLength(400, GridUnitType.Pixel));
        WrapPanel2.SetLayoutLength(Item1StarB, new GridLength(1, GridUnitType.Star));
    }

    public static Orientation ConvertStringToOrientation(string orientation) => orientation switch
    {
        "Vertical" => Orientation.Vertical,
        "Horizontal" => Orientation.Horizontal,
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

    public static VerticalAlignment ConvertStringToVerticalAlignment(string alignment) => alignment switch
    {
        "Top" => VerticalAlignment.Top,
        "Center" => VerticalAlignment.Center,
        "Bottom" => VerticalAlignment.Bottom,
        "Stretch" => VerticalAlignment.Stretch,
        _ => throw new System.NotImplementedException(),
    };

    public static WrapPanelItemsJustification ConvertStringToItemsJustification(string itemsJustification) => itemsJustification switch
    {
        "Automatic" => WrapPanelItemsJustification.Automatic,
        "Start" => WrapPanelItemsJustification.Start,
        "Center" => WrapPanelItemsJustification.Center,
        "End" => WrapPanelItemsJustification.End,
        "SpaceAround" => WrapPanelItemsJustification.SpaceAround,
        "SpaceBetween" => WrapPanelItemsJustification.SpaceBetween,
        "SpaceEvenly" => WrapPanelItemsJustification.SpaceEvenly,
        _ => throw new System.NotImplementedException(),
    };

    public static WrapPanelItemsStretch ConvertStringToItemsStretch(string stretchMethod) => stretchMethod switch
    {
        "None" => WrapPanelItemsStretch.None,
        "First" => WrapPanelItemsStretch.First,
        "Last" => WrapPanelItemsStretch.Last,
        "Equal" => WrapPanelItemsStretch.Equal,
        "Proportional" => WrapPanelItemsStretch.Proportional,
        _ => throw new System.NotImplementedException(),
    };
}
