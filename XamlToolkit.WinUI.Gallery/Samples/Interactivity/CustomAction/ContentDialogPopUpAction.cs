using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinRT;
using XamlToolkit.WinUI.Interactivity;

namespace XamlToolkit.WinUI.Gallery.Samples.Interactivity;

/// <summary>
/// A custom action that shows a <see cref="ContentDialog"/> when executed. This
/// mirrors how you implement <see cref="IAction"/> from scratch — see the sample's
/// C++ and IDL snippets for the native equivalent.
/// </summary>
public sealed partial class ContentDialogPopUpAction : DependencyObject, IAction
{
    [DynamicWindowsRuntimeCast(typeof(UIElement))]
    public object Execute(object sender, object parameter)
    {
        var dialog = new ContentDialog
        {
            Title = "Custom action",
            Content = "This dialog was shown by a custom IAction implementation (ContentDialogPopUpAction).",
            CloseButtonText = "OK",
        };

        if (sender is UIElement element && element.XamlRoot is not null)
        {
            dialog.XamlRoot = element.XamlRoot;
        }

        _ = dialog.ShowAsync();
        return null!;
    }
}
