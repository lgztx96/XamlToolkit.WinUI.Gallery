using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using Windows.UI;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleNumericOption("DesiredColumnWidth", 250, 80, 400, 1, Title = nameof(StaggeredLayout.DesiredColumnWidth))]
[SampleNumericOption("ColumnSpacing", 5, 0, 50, 1, Title = nameof(StaggeredLayout.ColumnSpacing))]
[SampleNumericOption("RowSpacing", 5, 0, 50, 1, Title = nameof(StaggeredLayout.RowSpacing))]
[SampleChoiceOption("ItemsStretchProperty", "None", "Fill", Title = nameof(StaggeredLayout.ItemsStretch))]
public sealed partial class StaggeredLayoutExample : UserControl
{
    public ObservableCollection<ColorItem> ColorsCollection { get; } = new();

    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((StaggeredLayoutExample)s).Bindings.StopTracking();

        var random = new Random();
        for (int i = 0; i < 80; i++)
        {
            ColorsCollection.Add(new ColorItem
            {
                Index = i,
                Height = random.Next(60, 220),
                Color = Color.FromArgb(255, (byte)random.Next(0, 255), (byte)random.Next(0, 255), (byte)random.Next(0, 255)),
            });
        }
    }

    public static StaggeredLayoutItemsStretch ConvertStringToStaggeredLayoutItemsStretch(string itemStretch) => itemStretch switch
    {
        "None" => StaggeredLayoutItemsStretch.None,
        "Fill" => StaggeredLayoutItemsStretch.Fill,
        _ => throw new System.NotImplementedException(),
    };
}
