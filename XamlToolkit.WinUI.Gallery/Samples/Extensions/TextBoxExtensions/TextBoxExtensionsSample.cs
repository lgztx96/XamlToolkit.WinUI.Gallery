namespace XamlToolkit.WinUI.Gallery.Samples.Extensions;

[SamplePage("TextBoxExtensions", "Extensions", "Attached properties for regex validation and input masks on TextBox.", "XamlToolkit.WinUI", Order = 8, Icon = "ms-appx:///Assets/Icons/Extensions.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.WinUI/Extensions/Text")]
[SamplePackage("XamlToolkit.WinUI", "XamlToolkit.WinUI.Native", "0.10.0-alpha")]
[SampleDoc("Samples/Extensions/TextBoxExtensions/TextBoxExtensions.md")]
[SampleExample("Samples/Extensions/TextBoxExtensions/TextBoxExtensions.Regex.toml", typeof(TextBoxRegexExample))]
[SampleExample("Samples/Extensions/TextBoxExtensions/TextBoxExtensions.Mask.toml", typeof(TextBoxMaskExample))]
public sealed partial class TextBoxExtensionsSample : SampleSectionPage
{
}
