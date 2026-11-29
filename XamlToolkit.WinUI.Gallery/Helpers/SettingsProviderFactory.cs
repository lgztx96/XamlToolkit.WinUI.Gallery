using Microsoft.Windows.Storage;

namespace XamlToolkit.WinUI.Gallery.Helpers;

/// <summary>
/// Picks the right <see cref="ApplicationDataContainer"/> depending on whether the app is
/// packaged (MSIX) or unpackaged, then wraps it in an <see cref="ISettingsProvider"/>.
/// </summary>
public static class SettingsProviderFactory
{
    private const string Publisher = "XamlToolkit";
    private const string ProductName = "XamlToolkit.WinUI.Gallery";

    public static ISettingsProvider CreateProvider()
    {
        var appData = NativeMethods.IsAppPackaged
            ? ApplicationData.GetDefault()
            : ApplicationData.GetForUnpackaged(Publisher, ProductName);

        return new ApplicationDataSettingsProvider(appData.LocalSettings);
    }
}
