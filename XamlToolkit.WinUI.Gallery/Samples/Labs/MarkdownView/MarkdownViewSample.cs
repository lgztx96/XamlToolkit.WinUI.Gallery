namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SamplePage("MarkdownView", "Labs", "A Direct2D Markdown renderer with animated GIF, WebP and APNG images, text selection, Reset/Append streaming and Mermaid support.", "XamlToolkit.WinUI.Markdown", Order = 7, Icon = "ms-appx:///Assets/Icons/MarkdownTextBlock.svg")]
[SampleSource("https://github.com/lgztx96/XamlToolkit.WinUI.Markdown/tree/master/winui-markdown")]
[SamplePackage("XamlToolkit.WinUI.Markdown", "XamlToolkit.WinUI.Markdown", "0.1.2-alpha")]
[SampleDoc("Samples/Labs/MarkdownView/MarkdownView.md")]
[SampleExample("Samples/Labs/MarkdownView/MarkdownView.Example.toml", typeof(MarkdownViewFullExample))]
[SampleExample("Samples/Labs/MarkdownView/MarkdownView.LiveEditor.toml", typeof(MarkdownViewLiveEditorExample))]
public sealed partial class MarkdownViewSample : SampleSectionPage
{
}
