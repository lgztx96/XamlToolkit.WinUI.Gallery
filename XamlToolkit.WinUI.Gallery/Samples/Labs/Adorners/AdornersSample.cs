namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SamplePage("Adorners", "Labs", "Overlay elements (badges, resize handles) on controls via AdornerLayer.Xaml without affecting layout.", "XamlToolkit.Labs.WinUI", Order = 1, Icon = "ms-appx:///Assets/Icons/Adorner.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.Labs.WinUI/Adorners")]
[SamplePackage("XamlToolkit.Labs.WinUI", "XamlToolkit.Labs.WinUI.Native", "0.10.0-alpha")]
[SampleDoc("Samples/Labs/Adorners/Adorners.md")]
[SampleExample("Samples/Labs/Adorners/Adorners.InfoBadgeWithoutAdorner.toml", typeof(InfoBadgeWithoutAdornerExample))]
[SampleExample("Samples/Labs/Adorners/Adorners.InfoBadge.toml", typeof(AdornersInfoBadgeExample))]
[SampleExample("Samples/Labs/Adorners/Adorners.TabBadge.toml", typeof(AdornersTabBadgeExample))]
[SampleExample("Samples/Labs/Adorners/Adorners.Highlight.toml", typeof(ElementHighlightAdornerExample))]
[SampleExample("Samples/Labs/Adorners/Adorners.Resize.toml", typeof(ResizeElementAdornerCanvasExample))]
public sealed partial class AdornersSample : SampleSectionPage
{
}
