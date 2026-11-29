using Microsoft.UI.Xaml.Controls;
using XamlToolkit.Labs.WinUI;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleBoolOption("CanRemoveTokens", false, Title = nameof(TokenView.CanRemoveTokens))]
public sealed partial class TokenViewRemoveExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((TokenViewRemoveExample)s).Bindings.StopTracking();
    }
}
