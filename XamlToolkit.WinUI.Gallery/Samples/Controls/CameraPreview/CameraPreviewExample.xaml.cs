using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleBoolOption("ShowCamera", true, Title = nameof(CameraPreview.IsFrameSourceGroupButtonVisible))]
public sealed partial class CameraPreviewExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((CameraPreviewExample)s).Bindings.StopTracking();

        Loaded += CameraPreviewSample_Loaded;
        Unloaded += CameraPreviewSample_Unloaded;
    }

    private async void CameraPreviewSample_Loaded(object sender, RoutedEventArgs e)
    {
        // Subscribed on load and removed on unload on purpose: a control event holds its handler
        // strongly, so a handler that is never removed keeps this sample alive — and with it the
        // control's own reference count, which then never reaches zero.
        CameraPreviewControl.PreviewFailed -= CameraPreviewControl_PreviewFailed;
        CameraPreviewControl.PreviewFailed += CameraPreviewControl_PreviewFailed;

        try
        {
            await CameraPreviewControl.StartAsync();
        }
        catch (Exception)
        {
            // No usable camera; PreviewFailed already surfaced the error in the InfoBar.
        }
    }

    private void CameraPreviewSample_Unloaded(object sender, RoutedEventArgs e)
    {
        CameraPreviewControl.PreviewFailed -= CameraPreviewControl_PreviewFailed;
        CameraPreviewControl.Stop();
    }

    private void CameraPreviewControl_PreviewFailed(object? sender, PreviewFailedEventArgs e)
    {
        ErrorBar.Message = e.Error;
        ErrorBar.IsOpen = true;
    }
}
