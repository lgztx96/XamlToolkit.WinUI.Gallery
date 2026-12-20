namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SamplePage("SettingsExpander", "Controls", "A SettingsCard that can be expanded to reveal additional settings below its header.", "XamlToolkit.WinUI.Controls", Order = 13, Icon = "ms-appx:///Assets/Icons/SettingsExpander.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.WinUI.Controls/SettingsControls")]
[SamplePackage("XamlToolkit.WinUI.Controls", "XamlToolkit.WinUI.Controls.Native", "0.10.0-alpha")]
[SampleDoc("Samples/Controls/SettingsExpander/SettingsExpander.md")]
[SampleExample("Samples/Controls/SettingsExpander/SettingsExpander.Basic.toml", typeof(SettingsExpanderBasicExample))]
[SampleExample("Samples/Controls/SettingsExpander/SettingsExpander.ItemsSource.toml", typeof(SettingsExpanderItemsSourceExample))]
[SampleExample("Samples/Controls/SettingsExpander/SettingsExpander.DragHandle.toml", typeof(SettingsExpanderDragHandleExample))]
[SampleExample("Samples/Controls/SettingsPage/SettingsPage.toml", typeof(SettingsPageExample))]
public sealed partial class SettingsExpanderSample : SampleSectionPage
{
}
