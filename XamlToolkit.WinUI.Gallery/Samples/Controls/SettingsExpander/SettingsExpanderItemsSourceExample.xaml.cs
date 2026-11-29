using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

public sealed partial class SettingsExpanderItemsSourceExample : UserControl
{
    public ObservableCollection<MyDataModel> MyDataSet { get; } =
    [
        new()
        {
            Name = "First Item",
            Info = "More about first item.",
            LinkDescription = "Click here for more on first item.",
            Url = new Uri("https://microsoft.com/"),
        },
        new()
        {
            Name = "Second Item",
            Info = "More about second item.",
            LinkDescription = "Click here for more on second item.",
            Url = new Uri("https://xbox.com/"),
        },
        new()
        {
            Name = "Third Item",
            Info = "More about third item.",
            LinkDescription = "Click here for more on third item.",
            Url = new Uri("https://toolkitlabs.dev/"),
        },
    ];

    public SettingsExpanderItemsSourceExample()
    {
        InitializeComponent();
        Unloaded += SettingsExpanderItemsSourceExample_Unloaded;
    }

    private void SettingsExpanderItemsSourceExample_Unloaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        Bindings.StopTracking();
    }
}

public class MyDataModel
{
    public string Name { get; set; } = string.Empty;

    public string Info { get; set; } = string.Empty;

    public string LinkDescription { get; set; } = string.Empty;

    public Uri Url { get; set; } = new("https://microsoft.com/");
}
