using Microsoft.UI.Xaml.Controls;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

public sealed partial class ConstrainedBoxMultipleExample : UserControl
{
    public ConstrainedBoxMultipleExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((ConstrainedBoxMultipleExample)s).Bindings.StopTracking();
        CheckerPattern.AspectRatio = AspectRatio.ConvertToAspectRatio("1:1");
    }
}
