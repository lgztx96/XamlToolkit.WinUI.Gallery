using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Extensions;

public sealed partial class AttachedDropShadowBasicExample : UserControl
{
    public AttachedDropShadowBasicExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((AttachedDropShadowBasicExample)s).Bindings.StopTracking();
    }
}
