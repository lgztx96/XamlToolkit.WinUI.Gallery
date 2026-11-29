using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinRT;
using XamlToolkit.WinUI.Gallery.Helpers;

namespace XamlToolkit.WinUI.Gallery.Pages;

public sealed partial class SettingsPage : Page
{
    private bool _loading;

    public SettingsPage()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _loading = true;
        ThemeMode.SelectedIndex = SettingsHelper.Current.SelectedAppTheme switch
        {
            ElementTheme.Light => 0,
            ElementTheme.Dark => 1,
            _ => 2,
        };
        NavigationLocation.SelectedIndex = SettingsHelper.Current.IsLeftMode ? 0 : 1;
        BackdropMode.SelectedIndex = SettingsHelper.Current.SelectedBackdrop switch
        {
            BackdropType.Mica => 0,
            BackdropType.MicaAlt => 1,
            BackdropType.Acrylic => 2,
            _ => 3,
        };
        _loading = false;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        ThemeMode.SelectionChanged -= ThemeMode_SelectionChanged;
        BackdropMode.SelectionChanged -= BackdropMode_SelectionChanged;
        NavigationLocation.SelectionChanged -= NavigationLocation_SelectionChanged;
    }

    [DynamicWindowsRuntimeCast(typeof(ComboBoxItem))]
    private void ThemeMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || ThemeMode.SelectedItem is not ComboBoxItem { Tag: string tag })
        {
            return;
        }

        var theme = tag switch
        {
            "Light" => ElementTheme.Light,
            "Dark" => ElementTheme.Dark,
            _ => ElementTheme.Default,
        };

        App.MainWindow.ApplyTheme(theme);
        SettingsHelper.Current.SelectedAppTheme = theme;
    }

    private void NavigationLocation_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || NavigationLocation.SelectedIndex < 0)
        {
            return;
        }

        bool isLeftMode = NavigationLocation.SelectedIndex == 0;
        App.MainWindow.ApplyNavigationDisplayMode(isLeftMode);
        SettingsHelper.Current.IsLeftMode = isLeftMode;
    }

    [DynamicWindowsRuntimeCast(typeof(ComboBoxItem))]
    private void BackdropMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || BackdropMode.SelectedItem is not ComboBoxItem { Tag: string tag })
        {
            return;
        }

        var backdrop = tag switch
        {
            "Mica" => BackdropType.Mica,
            "MicaAlt" => BackdropType.MicaAlt,
            "Acrylic" => BackdropType.Acrylic,
            _ => BackdropType.None,
        };

        App.MainWindow.ApplyBackdrop(backdrop);
        SettingsHelper.Current.SelectedBackdrop = backdrop;
    }
}
