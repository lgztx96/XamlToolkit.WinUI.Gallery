using Microsoft.UI.Xaml.Controls;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

public sealed partial class ConstrainedBoxAspectExample : UserControl
{
    public ConstrainedBoxAspectExample()
    {
        InitializeComponent();
        ConstrainedBox.AspectRatio = AspectRatio.ConvertToAspectRatio("16:3");
    }
}
