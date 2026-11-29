using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Interactivity;

public sealed partial class GoToStateActionExample : UserControl
{
    public GoToStateActionExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((GoToStateActionExample)s).Bindings.StopTracking();
    }
}
