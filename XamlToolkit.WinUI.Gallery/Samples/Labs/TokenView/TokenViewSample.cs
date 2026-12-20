namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SamplePage("TokenView", "Labs", "A selection control that presents items as removable tokens with optional icons; supports ItemsSource binding and per-token removal.", "XamlToolkit.Labs.WinUI", Order = 11, Icon = "ms-appx:///Assets/Icons/TokenView.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.Labs.WinUI/TokenView")]
[SamplePackage("XamlToolkit.Labs.WinUI", "XamlToolkit.Labs.WinUI.Native", "0.10.0-alpha")]
[SampleDoc("Samples/Labs/TokenView/TokenView.md")]
[SampleExample("Samples/Labs/TokenView/TokenView.Basic.toml", typeof(TokenViewBasicExample))]
[SampleExample("Samples/Labs/TokenView/TokenView.Remove.toml", typeof(TokenViewRemoveExample))]
[SampleExample("Samples/Labs/TokenView/TokenView.ItemsSource.toml", typeof(TokenViewItemsSourceExample))]
public sealed partial class TokenViewSample : SampleSectionPage
{
}
