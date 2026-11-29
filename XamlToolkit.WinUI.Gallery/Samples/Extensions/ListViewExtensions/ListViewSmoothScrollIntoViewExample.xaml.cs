using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using WinRT;

namespace XamlToolkit.WinUI.Gallery.Samples.Extensions;

public sealed partial class ListViewSmoothScrollIntoViewExample : UserControl
{
    public ObservableCollection<string> Items { get; } = [];

    public ListViewSmoothScrollIntoViewExample()
    {
        Items = GetOddEvenSource(51);

        InitializeComponent();
        Unloaded += static (s, _) => ((ListViewSmoothScrollIntoViewExample)s).Bindings.StopTracking();
    }

    [DynamicWindowsRuntimeCast(typeof(ListView))]
    private async void SmoothList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ListView listView && listView.SelectedIndex >= 0)
        {
            await ListViewExtensions.SmoothScrollIntoViewWithIndexAsync(listView, listView.SelectedIndex, ScrollItemPlacement.Center, false, true, 0, 0);
        }
    }

    private static ObservableCollection<string> GetOddEvenSource(int count)
    {
        ObservableCollection<string> oddEvenSource = [];

        for (int number = 0; number < count; number++)
        {
            var item = (number % 2) == 0 ? $"{number} - Even" : $"{number} - Odd";
            oddEvenSource.Add(item);
        }

        return oddEvenSource;
    }
}
