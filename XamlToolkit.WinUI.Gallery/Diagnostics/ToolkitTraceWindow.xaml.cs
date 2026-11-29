using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Windows.ApplicationModel.DataTransfer;
using WinRT;
using XamlToolkit.WinUI.Gallery.Helpers;

namespace XamlToolkit.WinUI.Gallery.Diagnostics;

/// <summary>
/// Window that listens to the toolkit's ETW provider and shows what the controls report: the
/// instances that are still alive, with their instance address and thread. Opened from the Trace
/// button in the main window's title bar.
/// </summary>
public sealed partial class ToolkitTraceWindow : Window
{
    private ToolkitTraceSession? _session;

    public ToolkitTraceWindow()
    {
        InitializeComponent();

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(TraceTitleBar);
        AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;

        RootGrid.ActualThemeChanged += OnActualThemeChanged;

        ApplyAppearance();
        SettingsHelper.Current.PropertyChanged += OnSettingsChanged;

        StateDot.Fill = ToolkitTraceVisuals.IdleBrush;

        if (!Environment.IsPrivilegedProcess)
        {
            ShowNotice(new ToolkitTraceNotice(
                "Events come from the toolkit's own provider",
                "A real-time ETW session needs Administrator — this process is not elevated. Restart the Gallery from an elevated prompt to listen.",
                ToolkitTraceNoticeKind.Informational));
        }

        Activated += OnFirstActivated;
        Closed += OnClosed;
    }

    public ToolkitTraceStore Store { get; } = new();

    private void OnActualThemeChanged(FrameworkElement sender, object args)
    {
        TitleBarHelper.ApplySystemThemeToCaptionButtons(this, sender.ActualTheme);
    }

    /// <summary>
    /// Follows the app's appearance settings — theme and backdrop — both at open and when the user
    /// changes them. The settings page pushes the theme into the main window itself, so a second
    /// window has to watch the settings instead.
    /// </summary>
    private void ApplyAppearance()
    {
        RootGrid.RequestedTheme = SettingsHelper.Current.SelectedAppTheme;

        SystemBackdrop = SettingsHelper.Current.SelectedBackdrop switch
        {
            BackdropType.Mica => new MicaBackdrop(),
            BackdropType.MicaAlt => new MicaBackdrop { Kind = MicaKind.BaseAlt },
            BackdropType.Acrylic => new DesktopAcrylicBackdrop(),
            _ => null,
        };

        TitleBarHelper.ApplySystemThemeToCaptionButtons(this, RootGrid.ActualTheme);
    }

    private void OnSettingsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(SettingsHelper.SelectedAppTheme) or nameof(SettingsHelper.SelectedBackdrop))
        {
            ApplyAppearance();
        }
    }

    [DynamicWindowsRuntimeCast(typeof(OverlappedPresenter))]
    private void OnAlwaysOnTopClick(object sender, RoutedEventArgs e)
    {
        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsAlwaysOnTop = AlwaysOnTopButton.IsChecked == true;
        }
    }

    private void OnFirstActivated(object sender, WindowActivatedEventArgs args)
    {
        Activated -= OnFirstActivated;
        FitToWorkArea();
        StartListening();
    }

    private void FitToWorkArea()
    {
        const double stripAspectRatio = 14.0 / 16.0;

        int height = (int)(AppWindow.Size.Height);
        int width = (int)(height * stripAspectRatio);

        AppWindow.Resize(new Windows.Graphics.SizeInt32(width, height));
    }

    private void OnClosed(object sender, WindowEventArgs args)
    {
        Closed -= OnClosed;
        RootGrid.ActualThemeChanged -= OnActualThemeChanged;
        SettingsHelper.Current.PropertyChanged -= OnSettingsChanged;

        if (_session is { } session)
        {
            session.StatusChanged -= OnStatusChanged;
            session.Notice -= OnNotice;
            session.Dispose();
            _session = null;
        }
    }

    private void OnListenClick(object sender, RoutedEventArgs e)
    {
        if (_session is { IsRunning: true })
        {
            StopListening();
        }
        else
        {
            StartListening();
        }
    }

    private void StartListening()
    {
        _session ??= new ToolkitTraceSession(
            OnBatch,
            DispatcherQueue,
            ThisProcessOnlyCheck.IsChecked == true ? Environment.ProcessId : 0);

        _session.StatusChanged += OnStatusChanged;
        _session.Notice += OnNotice;
        _session.Start();

        // A failed start (no Administrator) leaves a dead session behind; drop it so the button retries.
        if (!_session.IsRunning)
        {
            _session.StatusChanged -= OnStatusChanged;
            _session.Notice -= OnNotice;
            _session.Dispose();
            _session = null;
        }

        SetListeningVisual(_session is { IsRunning: true });
    }

    private void StopListening()
    {
        if (_session is null)
        {
            return;
        }

        _session.StatusChanged -= OnStatusChanged;
        _session.Notice -= OnNotice;
        _session.Dispose();
        _session = null;

        StatusText.Text = "Session stopped.";
        SetListeningVisual(false);
    }

    private void OnProcessFilterChanged(object sender, RoutedEventArgs e)
    {
        _session?.SetTargetProcess(ThisProcessOnlyCheck.IsChecked == true ? Environment.ProcessId : 0);
    }

    private void OnGcCollectClick(object sender, RoutedEventArgs e)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        GC.WaitForFullGCComplete();

        StatusText.Text = $"GC.Collect + WaitForPendingFinalizers done — managed heap {GC.GetTotalMemory(false) / (1024.0 * 1024.0):F1} MB. Watch the log for ObjectDestroyed.";
    }

    private void OnCopyProviderClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var package = new DataPackage();
            package.SetText($"{ToolkitTraceSession.ProviderName} {{{ToolkitTraceSession.ProviderGuid:D}}}");
            Clipboard.SetContent(package);

            StatusText.Text = "Provider name and GUID copied to the clipboard.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Could not copy: {ex.Message}";
        }
    }

    private void OnStatusChanged(string message) => StatusText.Text = message;

    private void OnNotice(ToolkitTraceNotice notice)
    {
        // Notices arrive from the UI thread when starting/stopping and from the ETW thread on a
        // processing error, so always marshal.
        DispatcherQueue.TryEnqueue(() => ShowNotice(notice));
    }

    private void ShowNotice(ToolkitTraceNotice notice)
    {
        NoticeBar.Severity = notice.Kind switch
        {
            ToolkitTraceNoticeKind.Warning => InfoBarSeverity.Warning,
            ToolkitTraceNoticeKind.Error => InfoBarSeverity.Error,
            _ => InfoBarSeverity.Informational
        };
        NoticeBar.Title = notice.Title;
        NoticeBar.Message = notice.Message;
        NoticeBar.IsOpen = true;
    }

    /// <summary>Runs on the UI thread; the session did the batching and marshalling already.</summary>
    private void OnBatch(IReadOnlyList<ToolkitTraceEntry> batch)
    {
        Store.Apply(batch);
        UpdateSummaries();
    }

    private void SetListeningVisual(bool listening)
    {
        StateDot.Fill = listening ? ToolkitTraceVisuals.ListeningBrush : ToolkitTraceVisuals.IdleBrush;
        StateText.Text = listening ? "Listening" : "Stopped";
        ListenButton.Content = listening ? "Stop" : "Start";
        AutomationProperties.SetName(ListenButton, listening ? "Stop listening" : "Start listening");

        // The process filter is applied when the session starts, so it cannot change while listening.
        ThisProcessOnlyCheck.IsEnabled = !listening;

        UpdateSummaries();
    }

    private void UpdateSummaries()
    {
        EventCountText.Text = $"Events: {Store.EventCount}";

        // Destroyed instances leave the list as soon as their event arrives, so everything listed
        // here is still alive.
        ObjectsSummaryText.Text = Store.Objects.Count == 0 ? "none" : $"{Store.Objects.Count} alive";

        ObjectsEmptyPanel.Visibility = Store.Objects.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }
}
