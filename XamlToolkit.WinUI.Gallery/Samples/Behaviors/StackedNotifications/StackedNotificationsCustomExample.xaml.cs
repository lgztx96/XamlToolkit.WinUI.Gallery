using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using XamlToolkit.WinUI.Behaviors;

namespace XamlToolkit.WinUI.Gallery.Samples.Behaviors;

public sealed partial class StackedNotificationsCustomExample : UserControl
{
    public StackedNotificationsCustomExample()
    {
        InitializeComponent();
    }

    private void CustomButton_Click(object sender, RoutedEventArgs e)
    {
        var notification = new Notification
        {
            Title = $"Notification {DateTimeOffset.Now}",
            Message = GetRandomText(),
            Severity = InfoBarSeverity.Informational,
        };

        CustomQueue.Show(notification);
    }

    private static int _current = 0;

    private static string GetRandomText() => (_current++ % 4) switch
    {
        1 => "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Donec sollicitudin bibendum enim at tincidunt. Praesent egestas ipsum ligula, nec tincidunt lacus semper non.",
        2 => "Pellentesque in risus eget leo rhoncus ultricies nec id ante.",
        3 => "Sed quis nisi quis nunc condimentum varius id consectetur metus. Duis mauris sapien, commodo eget erat ac, efficitur iaculis magna. Morbi eu velit nec massa pharetra cursus.",
        _ => "Fusce non quam egestas leo finibus interdum eu ac massa. Quisque nec justo leo. Aenean scelerisque placerat ultrices. Sed accumsan lorem at arcu commodo tristique.",
    };
}
