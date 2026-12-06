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
public sealed partial class WrapPanel2BasicExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((WrapPanel2BasicExample)s).Bindings.StopTracking();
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

    private int _index;

    private string[] LoremIpsumWords => LoremIpsum.Split(' ');

    private string LoremIpsum = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Nam fermentum placerat pretium. Phasellus molestie faucibus purus ut semper. Etiam felis ante, condimentum sed leo in, aliquam pharetra libero. Etiam ante ante, sagittis in semper eu, aliquam non sapien. Donec a pharetra magna. Suspendisse et nulla magna. Cras varius sem dolor, ac faucibus turpis malesuada ac. Maecenas rutrum tortor et faucibus rutrum. Vestibulum in gravida odio, non dapibus dui. Praesent leo tellus, vulputate sed sollicitudin id, fringilla quis ligula. Cras eget ex vitae purus pulvinar mattis. Vestibulum ante ipsum primis in faucibus orci luctus et ultrices posuere cubilia curae; Donec consectetur tellus id augue ultrices, eget congue tellus pharetra.";

    private void AddItemClick(object sender, RoutedEventArgs e)
    {
        AddItem();
    }

    private void Add5ItemsClick(object sender, RoutedEventArgs e)
    {
        for (int i = 0; i < 5; i++)
        {
            AddItem();
        }
    }

    private void ClearItemsClick(object sender, RoutedEventArgs e)
    {
        WrapPanel.Children.Clear();
        _index = 0;
    }

    private void AddItem()
    {
        _index = _index % LoremIpsumWords.Length;

        var currentWord = LoremIpsumWords[_index++];
        var border = new Border
        {
            Child = new TextBlock
            {
                Text = currentWord,
            },
        };

        WrapPanel.Children.Add(border);
    }
}
