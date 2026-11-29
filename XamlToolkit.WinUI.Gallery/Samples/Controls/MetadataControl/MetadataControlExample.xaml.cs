using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleTextOption("Separator", " • ", Title = nameof(MetadataControl.Separator))]
[SampleTextOption("AccessibleSeparator", ", ", Title = nameof(MetadataControl.AccessibleSeparator))]
public sealed partial class MetadataControlExample : UserControl
{
    private static readonly string[] Labels = "Lorem ipsum dolor sit amet consectetur adipiscing elit".Split(' ');

    private readonly Random _random = new();
    private ObservableCollection<MetadataItem> _units = null!;
    private RelayCommand<object> _command = null!;

    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((MetadataControlExample)s).Bindings.StopTracking();

        _units = new ObservableCollection<MetadataItem>
        {
            new MetadataItem { Label = GetRandomLabel() },
            new MetadataItem { Label = GetRandomLabel() },
        };

        var weak = new WeakReference<MetadataControlExample>(this);
        _command = new RelayCommand<object>(parameter =>
        {
            if (weak.TryGetTarget(out var page))
            {
                page.OnExecuteCommand(parameter);
            }
        });

        metadataControl.Items = _units;

    }

    private string GetRandomLabel() => Labels[_random.Next(Labels.Length)];

    private void OnExecuteCommand(object? parameter)
    {
        OutputTxt.Text = $"Command invoked - parameter: {parameter}";
    }

    private void AddLabel_Click(object sender, RoutedEventArgs e)
    {
        _units.Add(new MetadataItem { Label = GetRandomLabel() });
    }

    private void AddCommand_Click(object sender, RoutedEventArgs e)
    {
        var label = GetRandomLabel();
        _units.Add(new MetadataItem
        {
            Label = label,
            Command = _command,
            CommandParameter = label,
        });
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        OutputTxt.Text = string.Empty;
        _units.Clear();
    }
}
