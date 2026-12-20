namespace XamlToolkit.WinUI.Gallery.Samples.Behaviors;

[SamplePage("Header Behaviors", "Behaviors", "Behaviors for modifying an element's movement/response when scrolling within a ScrollViewer.", "XamlToolkit.WinUI.Behaviors", Order = 2, Icon = "ms-appx:///Assets/Icons/HeaderBehaviors.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.WinUI.Behaviors")]
[SamplePackage("XamlToolkit.WinUI.Behaviors", "XamlToolkit.WinUI.Behaviors.Native", "0.10.0-alpha")]
[SampleDoc("Samples/Behaviors/HeaderBehaviors.md")]
[SampleExample("Samples/Behaviors/FadeHeaderBehavior/FadeHeaderBehaviorSample.toml", typeof(FadeHeaderBehaviorExample))]
[SampleExample("Samples/Behaviors/QuickReturnHeaderBehavior/QuickReturnHeaderBehavior.GridView.toml", typeof(QuickReturnHeaderBehaviorExample))]
[SampleExample("Samples/Behaviors/QuickReturnHeaderBehavior/QuickReturnHeaderBehavior.ScrollViewer.toml", typeof(QuickReturnScrollViewerExample))]
[SampleExample("Samples/Behaviors/StickyHeaderBehavior/StickyHeaderBehavior.TreeView.toml", typeof(StickyHeaderBehaviorExample))]
[SampleExample("Samples/Behaviors/StickyHeaderBehavior/StickyHeaderBehavior.ItemsControl.toml", typeof(StickyHeaderItemsControlExample))]
public sealed partial class HeaderBehaviorsSample : SampleSectionPage
{
}
