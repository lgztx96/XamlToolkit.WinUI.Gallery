using Microsoft.UI.Xaml.Controls;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleBoolOption("IsCardExpanded", false, Title = nameof(SettingsExpander.IsExpanded))]
[SampleBoolOption("IsCardEnabled", true, Title = nameof(SettingsExpander.IsEnabled))]
public sealed partial class SettingsExpanderBasicExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += SettingsExpanderBasicExample_Unloaded;
    }

    private void SettingsExpanderBasicExample_Unloaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        Bindings.StopTracking();
    }
}
