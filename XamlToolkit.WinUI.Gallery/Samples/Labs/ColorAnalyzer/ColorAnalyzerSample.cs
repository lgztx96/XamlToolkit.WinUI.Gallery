namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SamplePage("ColorAnalyzer", "Labs", "Extract accent/base/dominant color palettes from an image and auto-adjust foreground contrast.", "XamlToolkit.Labs.WinUI", Order = 3, Icon = "ms-appx:///Assets/Icons/ColorPalette.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.Labs.WinUI/ColorAnalyzer")]
[SamplePackage("XamlToolkit.Labs.WinUI", "XamlToolkit.Labs.WinUI.Native", "0.10.0-alpha")]
[SampleDoc("Samples/Labs/ColorAnalyzer/ColorAnalyzer.md")]
[SampleExample("Samples/Labs/ColorAnalyzer/ColorAnalyzer.AccentColor.toml", typeof(AccentColorExample))]
[SampleExample("Samples/Labs/ColorAnalyzer/ColorAnalyzer.BaseColor.toml", typeof(BaseColorExample))]
[SampleExample("Samples/Labs/ColorAnalyzer/ColorAnalyzer.ColorWeight.toml", typeof(ColorWeightExample))]
[SampleExample("Samples/Labs/ColorAnalyzer/ColorAnalyzer.MultiplePalettes.toml", typeof(MultiplePaletteSelectorExample))]
[SampleExample("Samples/Labs/ColorAnalyzer/ColorAnalyzer.TextBlock.toml", typeof(TextBlockContrastExample))]
[SampleExample("Samples/Labs/ColorAnalyzer/ColorAnalyzer.SolidColorBrush.toml", typeof(SolidColorBrushContrastExample))]
public sealed partial class ColorAnalyzerSample : SampleSectionPage
{
}
