using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery;

/// <summary>
/// A strongly-typed item used by the <c>TokenizingTextBox</c> sample: an icon plus display text.
/// </summary>
public sealed partial class SampleDataType
{
    public Symbol Icon { get; set; }

    public string Text { get; set; } = string.Empty;

    public override string ToString()
    {
        return Text;
    }
}
