namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SamplePage("SettingsCard", "Controls", "A card-like control used to present a single setting with a header, description and optional action icon.", "XamlToolkit.WinUI.Controls", Order = 12, Icon = "ms-appx:///Assets/Icons/SettingsCard.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.WinUI.Controls/SettingsControls")]
[SamplePackage("XamlToolkit.WinUI.Controls", "XamlToolkit.WinUI.Controls.Native", "0.10.0-alpha")]
[SampleDoc("Samples/Controls/SettingsCard/SettingsCard.md")]
[SampleExample("Samples/Controls/SettingsCard/SettingsCard.Basic.toml", typeof(SettingsCardBasicExample))]
[SampleExample("Samples/Controls/SettingsCard/SettingsCard.Clickable.toml", typeof(SettingsCardClickableExample))]
[SampleExample("Samples/Controls/SettingsPage/SettingsPage.toml", typeof(SettingsPageExample))]
public sealed partial class SettingsCardSample : SampleSectionPage
{
}
