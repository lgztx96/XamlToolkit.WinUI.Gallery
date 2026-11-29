using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleBoolOption("IsAdornerVisible", true, Title = nameof(InfoBadge.Visibility))]
public sealed partial class AdornersInfoBadgeExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        //Unloaded += static (s, _) => ((AdornersInfoBadgeExample)s).Bindings.StopTracking();
    }
}
