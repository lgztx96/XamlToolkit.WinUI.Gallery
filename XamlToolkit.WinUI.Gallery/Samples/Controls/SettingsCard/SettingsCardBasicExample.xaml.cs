using Microsoft.UI.Xaml.Controls;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleBoolOption("IsCardEnabled", true, Title = nameof(SettingsCard.IsEnabled))]
public sealed partial class SettingsCardBasicExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((SettingsCardBasicExample)s).Bindings.StopTracking();
    }
}
