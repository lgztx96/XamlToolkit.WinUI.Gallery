using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleBoolOption("IsNotificationVisible", true, Title = nameof(InfoBadge.Visibility))]
public sealed partial class InfoBadgeWithoutAdornerExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((InfoBadgeWithoutAdornerExample)s).Bindings.StopTracking();
    }
}
