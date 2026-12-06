using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using Windows.UI;
using WinRT;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleNumericOption("DesiredColumnWidth", 250, 80, 400, 1, Title = nameof(StaggeredLayout.DesiredColumnWidth))]
[SampleNumericOption("ColumnSpacing", 5, 0, 50, 1, Title = nameof(StaggeredLayout.ColumnSpacing))]
[SampleNumericOption("RowSpacing", 5, 0, 50, 1, Title = nameof(StaggeredLayout.RowSpacing))]
[SampleChoiceOption("ItemsStretchProperty", "None", "Fill", Title = nameof(StaggeredLayout.ItemsStretch))]
public sealed partial class StaggeredLayoutExample : UserControl
{
    public ObservableCollection<ColorItem> ColorsCollection { get; set; } = [];

    [DynamicWindowsRuntimeCast(typeof(DataTemplate))]
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        StaggeredRepeater.ItemTemplate = (DataTemplate)Resources["StaggeredTemplate"];

        Unloaded += static (s, _) =>
        {
            var example = (StaggeredLayoutExample)s;
            example.StaggeredRepeater.ItemsSource = null;
            example.ColorsCollection = [];
            example.Bindings?.StopTracking();
            example.Resources?.Clear();
        };

        var random = Random.Shared;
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
        _ => throw new NotImplementedException(),
    };
}
