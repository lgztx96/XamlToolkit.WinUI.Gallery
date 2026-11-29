using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;

namespace XamlToolkit.WinUI.Gallery.Samples.Behaviors;

public sealed partial class StickyHeaderBehaviorExample : UserControl
{
    public ObservableCollection<ExplorerItem> Items { get; private set; }

    public StickyHeaderBehaviorExample()
    {
        Items = GetData();
        InitializeComponent();
        Unloaded += static (s, _) => ((StickyHeaderBehaviorExample)s).Bindings.StopTracking();
    }

    private static ObservableCollection<ExplorerItem> GetData()
    {
        var list = new ObservableCollection<ExplorerItem>();
        ExplorerItem folder1 = new ExplorerItem()
        {
            Name = "Work Documents",
            Children =
            {
                new ExplorerItem()
                {
                    Name = "Functional Specifications",
                    Children =
                    {
                        new ExplorerItem()
                        {
                            Name = "TreeView spec",
                        }
                    }
                },
                new ExplorerItem()
                {
                    Name = "Feature Schedule",
                },
                new ExplorerItem()
                {
                    Name = "Overall Project Plan",
                },
                new ExplorerItem()
                {
                    Name = "Feature Resources Allocation",
                }
            }
        };
        ExplorerItem folder2 = new ExplorerItem()
        {
            Name = "Personal Folder",
            Children =
            {
                new ExplorerItem()
                {
                    Name = "Home Remodel Folder",
                    Children =
                    {
                        new ExplorerItem()
                        {
                            Name = "Contractor Contact Info",
                        },
                        new ExplorerItem()
                        {
                            Name = "Paint Color Scheme",
                        },
                        new ExplorerItem()
                        {
                            Name = "Flooring Woodgrain type",
                        },
                        new ExplorerItem()
                        {
                            Name = "Kitchen Cabinet Style",
                        }
                    }
                }
            }
        };

        list.Add(folder1);
        list.Add(folder2);

        for (int i = 0; i < 40; i++)
        {
            list.Add(new() { Name = $"Folder {i + 1}" });
        }

        return list;
    }
}

public sealed class ExplorerItem
{
    public string? Name { get; set; }

    public ObservableCollection<ExplorerItem> Children { get; set; } = new();
}
