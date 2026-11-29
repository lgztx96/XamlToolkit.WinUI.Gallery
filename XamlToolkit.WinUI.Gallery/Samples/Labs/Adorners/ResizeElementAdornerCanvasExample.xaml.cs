using Microsoft.UI.Xaml.Controls;
using XamlToolkit.Labs.WinUI;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleBoolOption("IsAdornerVisible", false, Title = nameof(ResizeElementAdorner.Visibility))]
public sealed partial class ResizeElementAdornerCanvasExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        //Unloaded += static (s, _) => ((ResizeElementAdornerCanvasExample)s).Bindings.StopTracking();
    }
}
