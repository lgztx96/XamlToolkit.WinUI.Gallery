using Windows.UI;

namespace XamlToolkit.WinUI.Gallery;

/// <summary>
/// A simple data item used by the Staggered layout samples: an index plus the desired size and
/// fill color of one tile. Bound via <c>x:Bind</c> from the sample's <c>DataTemplate</c>.
/// </summary>
public sealed partial class ColorItem
{
    public int Index { get; set; }

    public double Width { get; set; }

    public double Height { get; set; }

    public Color Color { get; set; }
}
