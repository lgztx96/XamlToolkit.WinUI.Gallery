using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using XamlToolkit.Labs.WinUI;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleNumericOption("MQSpeed", 96, 48, 196, 1, Title = nameof(Marquee.Speed))]
[SampleChoiceOption("MQDirection", "Left", "Right", "Up", "Down", Title = nameof(Marquee.Direction))]
[SampleChoiceOption("MQBehavior", "Ticker", "Looping", "Bouncing", Title = nameof(Marquee.Behavior))]
[SampleBoolOption("MQAuto", true, Title = nameof(Marquee.AutoPlay))]
public sealed partial class MarqueeTextExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((MarqueeTextExample)s).Bindings.StopTracking();
        MarqueeControl.RepeatBehavior = new RepeatBehavior() { Type = RepeatBehaviorType.Forever };
    }

    public MarqueeBehavior ConvertStringToMarqueeBehavior(string str) => str switch
    {
        "Looping" => MarqueeBehavior.Looping,
        "Ticker" => MarqueeBehavior.Ticker,
        "Bouncing" => MarqueeBehavior.Bouncing,
        _ => throw new System.NotImplementedException(),
    };

    public MarqueeDirection ConvertStringToMarqueeDirection(string str) => str switch
    {
        "Left" => MarqueeDirection.Left,
        "Up" => MarqueeDirection.Up,
        "Right" => MarqueeDirection.Right,
        "Down" => MarqueeDirection.Down,
        _ => throw new System.NotImplementedException(),
    };

    private void StartMarquee_Click(object sender, RoutedEventArgs e) => MarqueeControl.StartMarquee();

    private void StopMarquee_Click(object sender, RoutedEventArgs e) => MarqueeControl.StopMarquee();

    private void ResumeMarquee_Click(object sender, RoutedEventArgs e) => MarqueeControl.ResumeMarquee();

    private void PauseMarquee_Click(object sender, RoutedEventArgs e) => MarqueeControl.PauseMarquee();
}
