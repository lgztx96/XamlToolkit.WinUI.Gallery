using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleBoolOption("HasLoaded", false, Title = "Content loaded")]
public sealed partial class ShimmerExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((ShimmerExample)s).Bindings.StopTracking();
    }

    public static Visibility ReverseVisibility(Visibility vis) => vis switch
    {
        Visibility.Collapsed => Visibility.Visible,
        Visibility.Visible => Visibility.Collapsed,
        _ => throw new System.NotImplementedException(),
    };
}
