using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using XamlToolkit.WinUI.Gallery.Samples.Animations.ConnectedAnimations;

namespace XamlToolkit.WinUI.Gallery.Samples.Animations;

public sealed partial class ConnectedAnimationsExample : UserControl
{
    public ConnectedAnimationsExample()
    {
        InitializeComponent();

        RootFrame.Navigate(typeof(FirstPage));

        Unloaded += (_, _) =>
        {
            RootFrame.Navigated -= Frame_Navigated;
            RootFrame.Navigating -= RootFrame_Navigating;
            BackButton.Click -= BackButton_Click;
            RootFrame.BackStack.Clear();
            RootFrame.Content = null;
            Content = null;
            RootFrame = null!;
        };
    }

    private void Frame_Navigated(object sender, NavigationEventArgs e)
    {
        BackButton.Visibility = RootFrame.CanGoBack ? Visibility.Visible : Visibility.Collapsed;
    }

    private void RootFrame_Navigating(object sender, NavigatingCancelEventArgs e)
    {
        if (e.SourcePageType == RootFrame.SourcePageType)
        {
            e.Cancel = true;
        }
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        RootFrame.GoBack(new SuppressNavigationTransitionInfo());
    }
}
