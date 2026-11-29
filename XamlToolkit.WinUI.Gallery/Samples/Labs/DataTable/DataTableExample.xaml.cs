using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

public sealed partial class DataTableExample : UserControl
{
    public ObservableCollection<InventoryItem> InventoryItems { get; } =
    [
        new() { Id = 1002, Name = "Hydra", Description = "Multiple Launch Rocket System-2 Hydra", Quantity = 1 },
        new() { Id = 3456, Name = "MA40 AR", Description = "Regular assault rifle - updated version of MA5B or MA37 AR", Quantity = 4 },
        new() { Id = 5698, Name = "Needler", Description = "Alien weapon well-known for its iconic design with pink crystals", Quantity = 2 },
        new() { Id = 7043, Name = "Ravager", Description = "An incendiary plasma launcher", Quantity = 1 },
    ];

    public DataTableExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((DataTableExample)s).Bindings.StopTracking();

        // DesiredWidth can't be set in XAML (GridLength conversion bug); set it in code-behind.
        IdColumn.DesiredWidth = new GridLength(80);
        QuantityColumn.DesiredWidth = new GridLength(100);
        DescriptionColumn.DesiredWidth = new GridLength(1, GridUnitType.Star);
    }
}
