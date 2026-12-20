namespace XamlToolkit.WinUI.Gallery.Samples.Behaviors;

[SamplePage("Behaviors", "Behaviors", "A behavior is a class that attaches to a XAML control and invokes an Action when triggered.", "XamlToolkit.WinUI.Behaviors", Order = 1, Icon = "ms-appx:///Assets/Icons/Behaviors.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.WinUI.Behaviors")]
[SamplePackage("XamlToolkit.WinUI.Behaviors", "XamlToolkit.WinUI.Behaviors.Native", "0.10.0-alpha")]
[SampleDoc("Samples/Behaviors/Behaviors.md")]
[SampleExample("Samples/Behaviors/KeyDownTriggerBehavior/KeyDownTriggerBehaviorSample.toml", typeof(KeyDownTriggerBehaviorExample))]
[SampleExample("Samples/Behaviors/AutoSelectBehavior/AutoSelectBehaviorSample.toml", typeof(AutoSelectBehaviorExample))]
[SampleExample("Samples/Behaviors/ViewportBehavior/ViewportBehaviorSample.toml", typeof(ViewportBehaviorExample))]
[SampleExample("Samples/Behaviors/FocusBehaviorButton/FocusBehaviorButtonSample.toml", typeof(FocusBehaviorButtonExample))]
[SampleExample("Samples/Behaviors/FocusBehaviorList/FocusBehaviorListSample.toml", typeof(FocusBehaviorListExample))]
[SampleExample("Samples/Behaviors/NavigateToUriAction/NavigateToUriActionSample.toml", typeof(NavigateToUriActionExample))]
public sealed partial class BehaviorsSample : SampleSectionPage
{
}
