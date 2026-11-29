using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

public sealed partial class SettingsExpanderDragHandleExample : UserControl
{
    public ObservableCollection<ExpandedCardInfo> MyDataSet { get; } =
    [
        new()
        {
            Name = "First Item",
            Info = "More about first item.",
            LinkDescription = "Click the link for more on first item.",
            Url = new Uri("https://microsoft.com/"),
        },
        new()
        {
            Name = "Second Item",
            Info = "More about second item.",
            LinkDescription = "Click the link for more on second item.",
            Url = new Uri("https://xbox.com/"),
        },
        new()
        {
            Name = "Third Item",
            Info = "More about third item.",
            LinkDescription = "Click the link for more on third item.",
            Url = new Uri("https://toolkitlabs.dev/"),
        },
    ];

    public SettingsExpanderDragHandleExample()
    {
        InitializeComponent();
        Unloaded += SettingsExpanderDragHandleExample_Unloaded;
    }

    private void SettingsExpanderDragHandleExample_Unloaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        Bindings.StopTracking();
    }
}

public partial class ExpandedCardInfo : ObservableObject
{
    public string Name { get; set; } = string.Empty;

    public string Info { get; set; } = string.Empty;

    public string LinkDescription { get; set; } = string.Empty;

    public Uri Url { get; set; } = new("https://microsoft.com/");

    [ObservableProperty]
    public partial bool IsExpanded { get; set; }
}
