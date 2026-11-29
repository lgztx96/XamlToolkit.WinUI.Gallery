using Microsoft.UI.Xaml;

namespace XamlToolkit.WinUI.Gallery.Helpers;

/// <summary>
/// App-wide strongly-typed settings. Add one property per setting; the property name becomes the
/// storage key automatically. Accessed through <see cref="Current"/>.
/// </summary>
public sealed partial class SettingsHelper : ObservableSettings
{
    private static readonly SettingsHelper instance = new(SettingsProviderFactory.CreateProvider());

    public static SettingsHelper Current => instance;

    private SettingsHelper(ISettingsProvider provider)
        : base(provider)
    {
    }

    public ElementTheme SelectedAppTheme
    {
        get => GetOrCreateDefault(ElementTheme.Default);
        set => Set(value);
    }

    public bool IsLeftMode
    {
        get => GetOrCreateDefault(true);
        set => Set(value);
    }

    public BackdropType SelectedBackdrop
    {
        get => GetOrCreateDefault(BackdropType.Mica);
        set => Set(value);
    }
}
