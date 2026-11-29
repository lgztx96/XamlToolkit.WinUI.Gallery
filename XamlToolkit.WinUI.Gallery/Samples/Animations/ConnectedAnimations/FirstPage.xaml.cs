using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;

namespace XamlToolkit.WinUI.Gallery.Samples.Animations.ConnectedAnimations;

public sealed partial class FirstPage : Page
{
    public FirstPage()
    {
        InitializeComponent();
    }

    private void Border_Tapped(object sender, TappedRoutedEventArgs e)
    {
        Frame.Navigate(typeof(SecondPage), null, new SuppressNavigationTransitionInfo());
    }
}
