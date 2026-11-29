using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using XamlToolkit.Labs.WinUI;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

public sealed partial class WrapPanel2ProportionalExample : UserControl
{
    public WrapPanel2ProportionalExample()
    {
        InitializeComponent();

        // LayoutLength can't be set in XAML (attached property conversion bug); set it in code-behind.
        WrapPanel2.SetLayoutLength(OpCode, new GridLength(6, GridUnitType.Star));
        WrapPanel2.SetLayoutLength(Rs1, new GridLength(5, GridUnitType.Star));
        WrapPanel2.SetLayoutLength(Rs2, new GridLength(5, GridUnitType.Star));
        WrapPanel2.SetLayoutLength(Immediate, new GridLength(16, GridUnitType.Star));
    }
}
