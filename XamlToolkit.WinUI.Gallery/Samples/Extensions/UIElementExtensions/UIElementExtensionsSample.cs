namespace XamlToolkit.WinUI.Gallery.Samples.Extensions;

[SamplePage("UIElementExtensions", "Extensions", "Attached properties for clipping a UIElement to its bounds and changing the cursor.", "XamlToolkit.WinUI", Order = 4, Icon = "ms-appx:///Assets/Icons/Extensions.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.WinUI/Extensions/Element")]
[SamplePackage("XamlToolkit.WinUI", "XamlToolkit.WinUI.Native", "0.10.0-alpha")]
[SampleDoc("Samples/Extensions/UIElementExtensions/UIElementExtensions.md")]
[SampleExample("Samples/Extensions/UIElementExtensions/UIElementExtensions.ClipToBounds.toml", typeof(ClipToBoundsExample))]
[SampleExample("Samples/Extensions/UIElementExtensions/UIElementExtensions.Cursor.toml", typeof(CursorExample))]
public sealed partial class UIElementExtensionsSample : SampleSectionPage
{
}
