namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SamplePage("Terminal", "Labs", "Embeds Windows Terminal's TermControl in a WinUI 3 page — a real cmd.exe runs behind it through a ConPTY connection.", "Microsoft.Terminal.Control", Order = 15, Icon = "ms-appx:///Assets/Icons/Terminal.svg")]
[SampleSource("https://github.com/lgztx96/XamlToolkit.WinUI.Terminal")]
[SamplePackage("Microsoft.Terminal.Control", "XamlToolkit.WinUI.Terminal", "0.2.0-alpha")]
[SampleExample("Samples/Labs/Terminal/Terminal.toml", typeof(TerminalExample))]
[SampleDoc("Samples/Labs/Terminal/Terminal.md")]
public sealed partial class TerminalSample : SampleSectionPage
{
}
