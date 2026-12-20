namespace XamlToolkit.WinUI.Gallery.Samples.Triggers;

[SamplePage("Triggers", "Triggers", "State triggers that activate visual states based on conditions such as element size, value equality, null or empty, network state, regex matching and hand preference.", "XamlToolkit.WinUI", Order = 1, Icon = "ms-appx:///Assets/Icons/Triggers.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.WinUI/Triggers")]
[SamplePackage("XamlToolkit.WinUI", "XamlToolkit.WinUI.Native", "0.10.0-alpha")]
[SampleExample("Samples/Triggers/Triggers.ControlSizeTrigger.toml", typeof(ControlSizeTriggerExample))]
[SampleExample("Samples/Triggers/Triggers.IsEqualStateTrigger.toml", typeof(IsEqualStateTriggerExample))]
[SampleExample("Samples/Triggers/Triggers.IsNotEqualStateTrigger.toml", typeof(IsNotEqualStateTriggerExample))]
[SampleExample("Samples/Triggers/Triggers.IsNullOrEmptyStateTrigger.toml", typeof(IsNullOrEmptyStateTriggerExample))]
[SampleExample("Samples/Triggers/Triggers.NetworkConnectionStateTrigger.toml", typeof(NetworkConnectionStateTriggerExample))]
[SampleExample("Samples/Triggers/Triggers.RegexStateTrigger.toml", typeof(RegexStateTriggerExample))]
[SampleExample("Samples/Triggers/Triggers.UserHandPreferenceStateTrigger.toml", typeof(UserHandPreferenceStateTriggerExample))]
public sealed partial class TriggersSample : SampleSectionPage
{
}
