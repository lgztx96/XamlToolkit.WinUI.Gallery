using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace XamlToolkit.WinUI.Gallery.Samples.Animations.ConnectedAnimations;

public sealed partial class FirstPage : Page
{
    public FirstPage()
    {
        InitializeComponent();

        Unloaded += OnUnloaded;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        ConnectedBorder.Tapped -= Border_Tapped;
    }

    private void Border_Tapped(object sender, TappedRoutedEventArgs e)
    {
        Frame.Navigate(typeof(SecondPage));
    }
}
