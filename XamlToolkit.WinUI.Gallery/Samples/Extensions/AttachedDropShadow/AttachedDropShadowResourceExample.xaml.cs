using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Extensions;

public sealed partial class AttachedDropShadowResourceExample : UserControl
{
    public AttachedDropShadowResourceExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((AttachedDropShadowResourceExample)s).Bindings.StopTracking();
    }
}
