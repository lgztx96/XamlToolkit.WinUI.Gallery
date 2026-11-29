using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Extensions;

public sealed partial class AttachedDropShadowStyleExample : UserControl
{
    public AttachedDropShadowStyleExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((AttachedDropShadowStyleExample)s).Bindings.StopTracking();
    }
}
