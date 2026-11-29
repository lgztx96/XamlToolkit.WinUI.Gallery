using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Storage.Pickers;
using System;
using System.Collections.Generic;
using System.IO;
using WinRT;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleChoiceOption("CropShapeMode", "Rectangular", "Circular", Title = nameof(ImageCropper.CropShape))]
[SampleChoiceOption("ThumbPlacementMode", "All", "Corners", Title = nameof(ImageCropper.ThumbPlacement))]
[SampleChoiceOption("AspectRatioMode", "Custom", "Square", "Landscape(16:9)", "Portrait(9:16)", "4:3", "3:2", Title = nameof(ImageCropper.AspectRatio))]
public sealed partial class ImageCropperExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((ImageCropperExample)s).Bindings.StopTracking();
    }

    [DynamicWindowsRuntimeCast(typeof(FrameworkElement))]
    private async void PickButton_Click(object sender, RoutedEventArgs e)
    {
        var element = (FrameworkElement)sender;
        var windowId = element.XamlRoot.ContentIslandEnvironment.AppWindowId;
        var picker = new FileOpenPicker(windowId)
        {
            ViewMode = PickerViewMode.Thumbnail,
            SuggestedStartLocation = PickerLocationId.PicturesLibrary,
        };
        picker.FileTypeFilter.Add(".png");
        picker.FileTypeFilter.Add(".jpg");
        picker.FileTypeFilter.Add(".jpeg");
        picker.FileTypeFilter.Add(".gif");

        var result = await picker.PickSingleFileAsync();
        if (result is not null)
        {
            DispatcherQueue.TryEnqueue(() => imageCropper.Source = new Uri(result.Path));
        }
    }

    [DynamicWindowsRuntimeCast(typeof(FrameworkElement))]
    private async void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        var element = (FrameworkElement)sender;
        var windowId = element.XamlRoot.ContentIslandEnvironment.AppWindowId;
        var picker = new FileSavePicker(windowId)
        {
            SuggestedStartLocation = PickerLocationId.PicturesLibrary,
            SuggestedFileName = "Cropped_Image",
        };

        picker.FileTypeChoices.Add("PNG Picture", new List<string> { ".png" });
        picker.FileTypeChoices.Add("JPEG Picture", new List<string> { ".jpg", ".jpeg" });
        picker.FileTypeChoices.Add("GIF Picture", new List<string> { ".gif" });

        var result = await picker.PickSaveFileAsync();
        if (result is not null)
        {
            var format = Path.GetExtension(result.Path).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => BitmapFileFormat.Jpeg,
                ".gif" => BitmapFileFormat.Gif,
                _ => BitmapFileFormat.Png
            };

            DispatcherQueue.TryEnqueue(async () => 
            {
                using var stream = File.Create(result.Path);
                await imageCropper.SaveAsync(stream.AsRandomAccessStream(), format, false);
            });
        }
    }

    public static ThumbPlacement ConvertStringToThumbPlacement(string placement) => placement switch
    {
        "All" => ThumbPlacement.All,
        "Corners" => ThumbPlacement.Corners,
        _ => throw new System.NotImplementedException(),
    };


    public static CropShape ConvertStringToCropShape(string cropshape) => cropshape switch
    {
        "Circular" => CropShape.Circular,
        "Rectangular" => CropShape.Rectangular,
        _ => throw new System.NotImplementedException(),
    };

    public static double? ConvertStringToAspectRatio(string ratio) => ratio switch
    {
        "Custom" => null,
        "Square" => 1,
        "Landscape(16:9)" => 16d / 9d,
        "Portrait(9:16)" => 9d / 16d,
        "4:3" => 4d / 3d,
        "3:2" => 3d / 2d,
        _ => throw new System.NotImplementedException(),
    };

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        imageCropper.Reset();
    }
}
