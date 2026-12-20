namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SamplePage("SwitchPresenter", "Layouts", "A ContentPresenter that acts like a switch statement for showing different UI based on a condition.", "XamlToolkit.WinUI.Controls", Order = 7, Icon = "ms-appx:///Assets/Icons/SwitchPresenter.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.WinUI.Controls/SwitchPresenter")]
[SamplePackage("XamlToolkit.WinUI.Controls", "XamlToolkit.WinUI.Controls.Native", "0.10.0-alpha")]
[SampleDoc("Samples/Controls/SwitchPresenter/SwitchPresenter.md")]
[SampleExample("Samples/Controls/SwitchPresenter/SwitchPresenter.Layout.toml", typeof(SwitchPresenterLayoutExample))]
[SampleExample("Samples/Controls/SwitchPresenter/SwitchPresenter.Value.toml", typeof(SwitchPresenterValueExample))]
[SampleExample("Samples/Controls/SwitchPresenter/SwitchPresenter.Loader.toml", typeof(SwitchPresenterLoaderExample))]
[SampleExample("Samples/Controls/SwitchPresenter/SwitchPresenter.Template.toml", typeof(SwitchPresenterTemplateExample))]
[SampleExample("Samples/Controls/SwitchPresenter/SwitchPresenter.SwitchConverter.toml", typeof(SwitchConverterBrushExample))]
public sealed partial class SwitchPresenterSample : SampleSectionPage
{
}
