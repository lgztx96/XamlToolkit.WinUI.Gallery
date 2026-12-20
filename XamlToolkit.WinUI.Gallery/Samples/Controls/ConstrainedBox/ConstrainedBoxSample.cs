namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SamplePage("ConstrainedBox", "Layouts", "A control that constrains the aspect ratio, scale, or multiple boundary alignment of its content.", "XamlToolkit.WinUI.Controls", Order = 1, Icon = "ms-appx:///Assets/Icons/ConstrainedBox.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.WinUI.Controls/ConstrainedBox")]
[SamplePackage("XamlToolkit.WinUI.Controls", "XamlToolkit.WinUI.Controls.Native", "0.10.0-alpha")]
[SampleDoc("Samples/Controls/ConstrainedBox/ConstrainedBox.md")]
[SampleExample("Samples/Controls/ConstrainedBox/ConstrainedBox.Aspect.toml", typeof(ConstrainedBoxAspectExample))]
[SampleExample("Samples/Controls/ConstrainedBox/ConstrainedBox.Scale.toml", typeof(ConstrainedBoxScaleExample))]
[SampleExample("Samples/Controls/ConstrainedBox/ConstrainedBox.Multiple.toml", typeof(ConstrainedBoxMultipleExample))]
public sealed partial class ConstrainedBoxSample : SampleSectionPage
{
}
