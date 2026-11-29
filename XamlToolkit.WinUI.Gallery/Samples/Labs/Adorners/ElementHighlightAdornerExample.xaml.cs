using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleBoolOption("IsAdornerVisible", false, Title = nameof(Border.Visibility))]
public sealed partial class ElementHighlightAdornerExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        //Unloaded += static (s, _) => ((ElementHighlightAdornerExample)s).Bindings.StopTracking();
    }
}
