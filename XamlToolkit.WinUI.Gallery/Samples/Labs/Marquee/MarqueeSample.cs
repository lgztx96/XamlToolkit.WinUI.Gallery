namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SamplePage("Marquee", "Labs", "A ticker-style control that scrolls its content continuously; drive it from pointer events or imperative controls.", "XamlToolkit.Labs.WinUI", Order = 7, Icon = "ms-appx:///Assets/Icons/Marquee.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.Labs.WinUI/Marquee")]
[SamplePackage("XamlToolkit.Labs.WinUI", "XamlToolkit.Labs.WinUI.Native", "0.10.0-alpha")]
[SampleDoc("Samples/Labs/Marquee/Marquee.md")]
[SampleExample("Samples/Labs/Marquee/Marquee.Text.toml", typeof(MarqueeTextExample))]
[SampleExample("Samples/Labs/Marquee/Marquee.Content.toml", typeof(MarqueeContentExample))]
[SampleExample("Samples/Labs/Marquee/Marquee.Behavior.toml", typeof(MarqueeBehaviorExample))]
public sealed partial class MarqueeSample : SampleSectionPage
{
}
