using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;
using XamlToolkit.Labs.WinUI;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

public sealed partial class CanvasLayoutExample : UserControl
{
    public CanvasLayoutExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((CanvasLayoutExample)s).Bindings.StopTracking();
    }

    public ObservableCollection<CanvasItem> Items { get; } = new()
    {
        new() { Left = 100, Top = 50, Width = 100, Height = 100, Text = "Item 1" },
        new() { Left = 400, Top = 250, Width = 200, Height = 200, Text = "Item 2" },
        new() { Left = 200, Top = 500, Width = 100, Height = 100, Text = "Item 3" },
        new() { Left = 1200, Top = 2500, Width = 100, Height = 100, Text = "Item 4" },
        new() { Left = 2200, Top = 1500, Width = 100, Height = 100, Text = "Item 5" },
        new() { Left = 1200, Top = 3500, Width = 100, Height = 100, Text = "Item 6" },
    };
}

public partial class CanvasItem : ICanvasLayoutItem
{
    public int Left { get; set; }

    public int Top { get; set; }

    public int Width { get; set; }

    public int Height { get; set; }

    public bool IsInView { get; set; }

    public string Text { get; set; } = string.Empty;
}
