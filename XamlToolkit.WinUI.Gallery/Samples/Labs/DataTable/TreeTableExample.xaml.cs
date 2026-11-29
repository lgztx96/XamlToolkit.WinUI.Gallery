using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

public sealed partial class TreeTableExample : UserControl
{
    public ObservableCollection<InventoryItem> InventoryItems { get; } =
    [
        new()
        {
            Id = 1,
            Name = "Laptop",
            Description = "A portable computer",
            Quantity = 10,
            SubItems =
            [
                new() { Id = 11, Name = "Battery", Description = "A rechargeable power source", Quantity = 20, SubItems = [new() { Id = 111, Name = "Anode", Description = "Oxidized electrodes made of powered zinc.", Quantity = 10 }, new() { Id = 112, Name = "Cathode", Description = "Electrode reduced by chemical reaction made of carbon.", Quantity = 10 }] },
                new() { Id = 12, Name = "Charger", Description = "A device that plugs into an outlet and charges the battery", Quantity = 15 },
            ],
        },
        new()
        {
            Id = 2,
            Name = "Printer",
            Description = "A device that prints documents",
            Quantity = 5,
            SubItems =
            [
                new() { Id = 21, Name = "Ink cartridge", Description = "A container that holds ink for printing", Quantity = 30 },
                new() { Id = 22, Name = "Paper", Description = "A thin material that can be printed on", Quantity = 100 },
            ],
        },
        new()
        {
            Id = 3,
            Name = "Mouse",
            Description = "A device that controls the cursor on the screen",
            Quantity = 8,
            SubItems =
            [
                new() { Id = 31, Name = "USB cable", Description = "A cable that connects the mouse to the computer", Quantity = 10 },
                new() { Id = 32, Name = "Battery", Description = "A power source for wireless mice", Quantity = 12, SubItems = [new() { Id = 321, Name = "Anode", Description = "Oxidized electrodes made of powered zinc.", Quantity = 10 }, new() { Id = 322, Name = "Cathode", Description = "Electrode reduced by chemical reaction made of carbon.", Quantity = 10 }] },
            ],
        },
        new()
        {
            Id = 4,
            Name = "Keyboard",
            Description = "A device that allows typing text and commands",
            Quantity = 6,
            SubItems =
            [
                new() { Id = 41, Name = "USB cable", Description = "A cable that connects the keyboard to the computer", Quantity = 8 },
                new() { Id = 42, Name = "Battery", Description = "A power source for wireless keyboards", Quantity = 10, SubItems = [new() { Id = 421, Name = "Anode", Description = "Oxidized electrodes made of powered zinc.", Quantity = 10 }, new() { Id = 422, Name = "Cathode", Description = "Electrode reduced by chemical reaction made of carbon.", Quantity = 10 }] },
            ],
        },
    ];

    public TreeTableExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((TreeTableExample)s).Bindings.StopTracking();

        // DesiredWidth can't be set in XAML (GridLength conversion bug); set it in code-behind.
        IdColumn.DesiredWidth = GridLength.Auto;
        QuantityColumn.DesiredWidth = new GridLength(100);
        DescriptionColumn.DesiredWidth = new GridLength(1, GridUnitType.Star);
    }
}
