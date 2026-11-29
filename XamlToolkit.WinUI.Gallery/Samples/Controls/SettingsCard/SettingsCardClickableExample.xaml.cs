using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using XamlToolkit.WinUI.Controls;
using XamlToolkit.WinUI.Gallery.Helpers;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleBoolOption("IsCardEnabled", true, Title = nameof(SettingsCard.IsEnabled))]
public sealed partial class SettingsCardClickableExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Loaded += SettingsCardClickableExample_Loaded;
        Unloaded += SettingsCardClickableExample_Unloaded;
    }

    private void SettingsCardClickableExample_Loaded(object sender, RoutedEventArgs e)
    {
        ClickableCard.Click -= OnCardClicked;
        ClickableCard.Click += OnCardClicked;
        ActionIconCard.Click -= OnCardClicked;
        ActionIconCard.Click += OnCardClicked;
        HiddenActionIconCard.Click -= OnCardClicked;
        HiddenActionIconCard.Click += OnCardClicked;
    }

    private void SettingsCardClickableExample_Unloaded(object sender, RoutedEventArgs e)
    {
        ClickableCard.Click -= OnCardClicked;
        ActionIconCard.Click -= OnCardClicked;
        HiddenActionIconCard.Click -= OnCardClicked;
        Bindings.StopTracking();
        ToolTipHelper.ClearToolTips(ActionIconCard);
    }

    private async void OnCardClicked(object sender, RoutedEventArgs e)
    {
        await Windows.System.Launcher.LaunchUriAsync(new Uri("https://www.microsoft.com"));
    }
}
