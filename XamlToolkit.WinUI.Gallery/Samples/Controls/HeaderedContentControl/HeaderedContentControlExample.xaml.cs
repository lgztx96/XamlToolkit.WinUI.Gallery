using Microsoft.UI.Xaml.Controls;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleChoiceOption("OrientationMode", "Vertical", "Horizontal", Title = nameof(HeaderedContentControl.Orientation))]
public sealed partial class HeaderedContentControlExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((HeaderedContentControlExample)s).Bindings.StopTracking();
    }
}
