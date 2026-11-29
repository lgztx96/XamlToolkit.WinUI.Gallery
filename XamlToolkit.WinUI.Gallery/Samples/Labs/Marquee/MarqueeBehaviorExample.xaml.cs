using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using WinRT;
using XamlToolkit.Labs.WinUI;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

public sealed partial class MarqueeBehaviorExample : UserControl
{
    public MarqueeBehaviorExample()
    {
        InitializeComponent();
        Loop1Marquee.RepeatBehavior = new RepeatBehavior(1);
        MarqueeControl.RepeatBehavior = new RepeatBehavior() { Type = RepeatBehaviorType.Forever };
        Loaded += MarqueeBehaviorExample_Loaded;
        Unloaded += MarqueeBehaviorExample_Unloaded;
    }

    private void MarqueeBehaviorExample_Loaded(object sender, RoutedEventArgs e)
    {
        Loop1Marquee.PointerEntered -= Loop1Marquee_PointerEntered;
        Loop1Marquee.PointerEntered += Loop1Marquee_PointerEntered;
        MarqueeControl.PointerEntered -= MarqueeControl_PointerEntered;
        MarqueeControl.PointerEntered += MarqueeControl_PointerEntered;
        MarqueeControl.PointerExited -= MarqueeControl_PointerExited;
        MarqueeControl.PointerExited += MarqueeControl_PointerExited;
    }

    [DynamicWindowsRuntimeCast(typeof(Marquee))]
    private static void Loop1Marquee_PointerEntered(object sender, PointerRoutedEventArgs e) => (sender as Marquee)!.StartMarquee();

    [DynamicWindowsRuntimeCast(typeof(Marquee))]
    private static void MarqueeControl_PointerEntered(object sender, PointerRoutedEventArgs e) => (sender as Marquee)!.PauseMarquee();

    [DynamicWindowsRuntimeCast(typeof(Marquee))]
    private static void MarqueeControl_PointerExited(object sender, PointerRoutedEventArgs e) => (sender as Marquee)!.StartMarquee();

    private void MarqueeBehaviorExample_Unloaded(object sender, RoutedEventArgs e)
    {
        Loop1Marquee.PointerEntered -= Loop1Marquee_PointerEntered;
        MarqueeControl.PointerEntered -= MarqueeControl_PointerEntered;
        MarqueeControl.PointerExited -= MarqueeControl_PointerExited;
    }
}
