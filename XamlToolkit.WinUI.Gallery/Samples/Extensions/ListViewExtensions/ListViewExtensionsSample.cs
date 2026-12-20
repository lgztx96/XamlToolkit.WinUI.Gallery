namespace XamlToolkit.WinUI.Gallery.Samples.Extensions;

[SamplePage("ListViewExtensions", "Extensions", "Attached properties for alternate row colors and smooth scrolling on ListViewBase.", "XamlToolkit.WinUI", Order = 6, Icon = "ms-appx:///Assets/Icons/Extensions.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.WinUI/Extensions/ListViewBase")]
[SamplePackage("XamlToolkit.WinUI", "XamlToolkit.WinUI.Native", "0.10.0-alpha")]
[SampleDoc("Samples/Extensions/ListViewExtensions/ListViewExtensions.md")]
[SampleExample("Samples/Extensions/ListViewExtensions/ListViewExtensions.AlternateColor.toml", typeof(ListViewAlternateColorExample))]
[SampleExample("Samples/Extensions/ListViewExtensions/ListViewExtensions.SmoothScrollIntoView.toml", typeof(ListViewSmoothScrollIntoViewExample))]
public sealed partial class ListViewExtensionsSample : SampleSectionPage
{
}
