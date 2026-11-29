using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using System;
using System.Numerics;

namespace XamlToolkit.WinUI.Gallery.Samples.Animations;

public sealed partial class AnimationsImplicitExample : UserControl
{
    public AnimationsImplicitExample()
    {
        InitializeComponent();
    }

    private void Visibility_Click(object sender, RoutedEventArgs e)
    {
        Element.Visibility = Element.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
    }

    private void Move_Click(object sender, RoutedEventArgs e)
    {
        Canvas.SetTop(Element, Random.Shared.NextDouble() * ActualHeight);
        Canvas.SetLeft(Element, Random.Shared.NextDouble() * ActualWidth);
    }

    private void Scale_Click(object sender, RoutedEventArgs e)
    {
        var visual = ElementCompositionPreview.GetElementVisual(Element);
        visual.Scale = new Vector3(
            (float)Random.Shared.NextDouble() * 2,
            (float)Random.Shared.NextDouble() * 2,
            1);
    }
}
