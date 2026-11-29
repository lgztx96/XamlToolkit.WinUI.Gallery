using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

public sealed partial class DataTableVirtualizationExample : UserControl
{
    private const int NumberOfRows = 10000;

    public ObservableCollection<InventoryItem> InventoryItems { get; }

    public DataTableVirtualizationExample()
    {
        var items = new InventoryItem[NumberOfRows];
        for (int i = 0; i < NumberOfRows; i++)
        {
            items[i] = new InventoryItem
            {
                Id = i,
                Name = i.ToString(),
                Description = i.ToString(),
                Quantity = i,
            };
        }

        items[6].Name = "Hello, testing!";
        items[1500].Description = "This is a very long description that should have been out of view at the start...";

        InventoryItems = new ObservableCollection<InventoryItem>(items);

        InitializeComponent();
        Unloaded += static (s, _) => ((DataTableVirtualizationExample)s).Bindings.StopTracking();
    }
}
