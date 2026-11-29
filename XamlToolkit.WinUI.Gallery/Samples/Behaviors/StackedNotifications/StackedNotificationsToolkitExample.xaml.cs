using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Behaviors;

public sealed partial class StackedNotificationsToolkitExample : UserControl
{
    public StackedNotificationsToolkitExample()
    {
        InitializeComponent();
    }

    private void SimpleButton_Click(object sender, RoutedEventArgs e)
    {
        // Show our notification for 2 seconds
        SimpleQueue.Show(GetRandomText(), 2000, "");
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
