using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Extensions;

[SampleBoolOption("IsClipped", true, Title = "ClipToBounds")]
public sealed partial class ClipToBoundsExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((ClipToBoundsExample)s).Bindings.StopTracking();
    }
}
