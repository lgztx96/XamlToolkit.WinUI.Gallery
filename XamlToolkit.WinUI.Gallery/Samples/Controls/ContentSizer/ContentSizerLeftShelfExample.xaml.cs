using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

public sealed partial class ContentSizerLeftShelfExample : UserControl
{
    public ContentSizerLeftShelfExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((ContentSizerLeftShelfExample)s).Bindings.StopTracking();
    }
}
