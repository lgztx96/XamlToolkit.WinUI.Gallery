using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

public sealed partial class RivePlayerExample : UserControl
{
    public RivePlayerExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((RivePlayerExample)s).Bindings.StopTracking();
    }

    private void FailureButton_Click(object sender, RoutedEventArgs e) => FailureTrigger.Fire();

    private void SuccessButton_Click(object sender, RoutedEventArgs e) => SuccessTrigger.Fire();
}
