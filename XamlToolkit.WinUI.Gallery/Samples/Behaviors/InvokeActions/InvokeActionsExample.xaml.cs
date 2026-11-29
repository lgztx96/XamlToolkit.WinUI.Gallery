using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Behaviors;

public sealed partial class InvokeActionsExample : UserControl
{
    public InvokeActionsExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((InvokeActionsExample)s).Bindings.StopTracking();
    }
}
