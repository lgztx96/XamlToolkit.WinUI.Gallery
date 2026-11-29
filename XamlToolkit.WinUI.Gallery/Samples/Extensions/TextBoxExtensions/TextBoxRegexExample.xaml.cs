using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Extensions;

public sealed partial class TextBoxRegexExample : UserControl
{
    public TextBoxRegexExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((TextBoxRegexExample)s).Bindings.StopTracking();
    }
}
