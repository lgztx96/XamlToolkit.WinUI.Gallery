using Microsoft.UI.Xaml.Controls;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleBoolOption("LoadingState", true, Title = nameof(SwitchPresenter.Value))]
public sealed partial class SwitchPresenterLoaderExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((SwitchPresenterLoaderExample)s).Bindings.StopTracking();
    }
}
