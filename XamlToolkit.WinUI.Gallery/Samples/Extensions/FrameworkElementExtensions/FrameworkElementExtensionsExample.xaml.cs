using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinRT;

namespace XamlToolkit.WinUI.Gallery.Samples.Extensions;

public sealed partial class FrameworkElementExtensionsExample : UserControl
{
    public FrameworkElementExtensionsExample()
    {
        InitializeComponent();
        Loaded += FrameworkElementExtensionsExample_Loaded;
    }

    [DynamicWindowsRuntimeCast(typeof(StackPanel))]
    private void FrameworkElementExtensionsExample_Loaded(object sender, RoutedEventArgs e)
    {
        var ancestor = FrameworkElementExtensions.GetAncestor(AncestorProbe);

        ResultText.Text = ancestor is StackPanel panel
            ? $"Resolved ancestor is a StackPanel with Spacing = {panel.Spacing}."
            : $"Resolved ancestor: {ancestor?.GetType().Name ?? "<null>"}";
    }
}
