using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

public sealed partial class ContentSizerTopShelfExample : UserControl
{
    public ContentSizerTopShelfExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((ContentSizerTopShelfExample)s).Bindings.StopTracking();
    }
}
