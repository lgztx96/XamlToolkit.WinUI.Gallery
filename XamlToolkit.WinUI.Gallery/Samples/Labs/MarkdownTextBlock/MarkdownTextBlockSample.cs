namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SamplePage("MarkdownTextBlock", "Labs", "A fast Markdown renderer for headers, lists, code, quotes, tables, links, images, math and diagrams, with customizable theming.", "XamlToolkit.WinUI.Markdown", Order = 6, Icon = "ms-appx:///Assets/Icons/MarkdownTextBlock.svg")]
[SampleSource("https://github.com/lgztx96/XamlToolkit.WinUI.Markdown/tree/master/winui-markdown")]
[SamplePackage("XamlToolkit.WinUI.Markdown", "XamlToolkit.WinUI.Markdown", "0.1.2-alpha")]
[SampleDoc("Samples/Labs/MarkdownTextBlock/MarkdownTextBlock.md")]
[SampleExample("Samples/Labs/MarkdownTextBlock/MarkdownTextBlock.Example.toml", typeof(MarkdownTextBlockFullExample))]
[SampleExample("Samples/Labs/MarkdownTextBlock/MarkdownTextBlock.LiveEditor.toml", typeof(MarkdownTextBlockLiveEditorExample))]
[SampleExample("Samples/Labs/MarkdownTextBlock/MarkdownTextBlock.CustomTheme.toml", typeof(MarkdownTextBlockCustomThemeExample))]
public sealed partial class MarkdownTextBlockSample : SampleSectionPage
{
}
