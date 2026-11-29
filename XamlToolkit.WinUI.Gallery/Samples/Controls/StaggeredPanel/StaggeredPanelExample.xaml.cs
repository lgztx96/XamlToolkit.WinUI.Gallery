using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using Windows.UI;
using WinRT;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleNumericOption("DesiredColumnWidth", 250, 50, 400, 1, Title = nameof(StaggeredPanel.DesiredColumnWidth))]
[SampleNumericOption("ColumnSpacing", 5, 0, 50, 1, Title = nameof(StaggeredPanel.ColumnSpacing))]
[SampleNumericOption("RowSpacing", 5, 0, 50, 1, Title = nameof(StaggeredPanel.RowSpacing))]
public sealed partial class StaggeredPanelExample : UserControl
{
    public ObservableCollection<ColorItem> ColorsCollection { get; } = [];

    private StaggeredPanel? _staggeredPanel;

    [DynamicWindowsRuntimeCast(typeof(StaggeredPanel))]
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((StaggeredPanelExample)s).Bindings.StopTracking();

        Loaded += (s, e) => 
        {
            _staggeredPanel = gridView.ItemsPanelRoot as StaggeredPanel;

            if (_staggeredPanel is not null)
            {
                _staggeredPanel.ColumnSpacing = ColumnSpacing;
                _staggeredPanel.DesiredColumnWidth = DesiredColumnWidth;
                _staggeredPanel.RowSpacing = RowSpacing;

                PropertyChanged += StaggeredPanelExample_PropertyChanged;
            }
        };

        var random = new Random();
        for (int i = 0; i < random.Next(100, 200); i++)
        {
            ColorsCollection.Add(new ColorItem
            {
                Index = i,
                Width = random.Next(50, 250),
                Height = random.Next(50, 250),
                Color = Color.FromArgb(255, (byte)random.Next(0, 255), (byte)random.Next(0, 255), (byte)random.Next(0, 255)),
            });
        }
    }

    private void StaggeredPanelExample_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ColumnSpacing))
        {
            _staggeredPanel!.ColumnSpacing = ColumnSpacing;
        }
        else if (e.PropertyName == nameof(DesiredColumnWidth))
        {
            _staggeredPanel!.DesiredColumnWidth = DesiredColumnWidth;
        }
        else if (e.PropertyName == nameof(RowSpacing))
        {
            _staggeredPanel!.RowSpacing = RowSpacing;
        }
    }
}
