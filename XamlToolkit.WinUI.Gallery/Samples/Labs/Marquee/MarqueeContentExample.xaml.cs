using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using System;
using System.Collections.ObjectModel;
using Windows.UI;
using XamlToolkit.Labs.WinUI;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleNumericOption("MQSpeed", 96, 48, 196, 1, Title = nameof(Marquee.Speed))]
[SampleChoiceOption("MQDirection", "Left", "Right", "Up", "Down", Title = nameof(Marquee.Direction))]
[SampleChoiceOption("MQBehavior", "Ticker", "Looping", "Bouncing", Title = nameof(Marquee.Behavior))]
public sealed partial class MarqueeContentExample : UserControl
{
    public MarqueeSampleItems Data { get; } = new();

    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((MarqueeContentExample)s).Bindings.StopTracking();

        for (int i = 0; i < 15; i++)
        {
            AddItem_Click(this, null);
        }

        MarqueeControl.RepeatBehavior = new RepeatBehavior() { Type = RepeatBehaviorType.Forever };
    }

    private MarqueeBehavior ConvertStringToMarqueeBehavior(string str) => str switch
    {
        "Looping" => MarqueeBehavior.Looping,
        "Ticker" => MarqueeBehavior.Ticker,
        "Bouncing" => MarqueeBehavior.Bouncing,
        _ => throw new System.NotImplementedException(),
    };

    private MarqueeDirection ConvertStringToMarqueeDirection(string str) => str switch
    {
        "Left" => MarqueeDirection.Left,
        "Up" => MarqueeDirection.Up,
        "Right" => MarqueeDirection.Right,
        "Down" => MarqueeDirection.Down,
        _ => throw new System.NotImplementedException(),
    };

    private void AddItem_Click(object sender, RoutedEventArgs? e)
    {
        var rand = new Random();
        Data.Items.Add(new MarqueeSampleItem
        {
            Name = $"Item {Data.Items.Count + 1}",
            Brush = new SolidColorBrush(Color.FromArgb(255, (byte)rand.Next(256), (byte)rand.Next(256), (byte)rand.Next(256))),
        });
    }
}

public class MarqueeSampleItems
{
    public ObservableCollection<MarqueeSampleItem> Items { get; } = new();
}

public record MarqueeSampleItem
{
    public string? Name { get; set; }

    public Brush? Brush { get; set; }
}
