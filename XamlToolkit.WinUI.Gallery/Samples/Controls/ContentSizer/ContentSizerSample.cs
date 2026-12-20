namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SamplePage("ContentSizer", "Controls", "A control that resizes any element, usually its parent, to create an expandable shelf.", "XamlToolkit.WinUI.Controls", Order = 14, Icon = "ms-appx:///Assets/Icons/ContentSizer.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.WinUI.Controls/Sizers")]
[SamplePackage("XamlToolkit.WinUI.Controls", "XamlToolkit.WinUI.Controls.Native", "0.10.0-alpha")]
[SampleExample("Samples/Controls/ContentSizer/ContentSizer.LeftShelf.toml", typeof(ContentSizerLeftShelfExample))]
[SampleExample("Samples/Controls/ContentSizer/ContentSizer.TopShelf.toml", typeof(ContentSizerTopShelfExample))]
public sealed partial class ContentSizerSample : SampleSectionPage
{
}
