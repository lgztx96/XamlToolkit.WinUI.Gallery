using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.ComponentModel;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleChoiceOption("ImageName", "Flowers.jpg", "Headphones.jpg", "Paint.jpg", Title = "Sample image")]
public sealed partial class MultiplePaletteSelectorExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) =>
        {
            var example = (MultiplePaletteSelectorExample)s;
            example.SampledImage.ImageOpened -= example.SampledImage_ImageOpened;
            example.PropertyChanged -= example.OnPropertyChanged;
            example.Bindings.StopTracking();
        };
        PropertyChanged += OnPropertyChanged;
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ImageName))
        {
            SampledImage.Source = new BitmapImage(new Uri($"ms-appx:///Assets/StockImages/{ImageName}"));
        }
    }

    private void SampledImage_ImageOpened(object sender, RoutedEventArgs e)
    {
        Sampler.UpdatePalette();
    }
}
