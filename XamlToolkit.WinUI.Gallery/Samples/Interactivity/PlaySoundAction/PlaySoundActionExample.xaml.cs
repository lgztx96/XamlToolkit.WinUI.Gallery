using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Interactivity;

public sealed partial class PlaySoundActionExample : UserControl
{
    public PlaySoundActionExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((PlaySoundActionExample)s).Bindings.StopTracking();
    }
}
