using Microsoft.Terminal.Control;
using Microsoft.Terminal.TerminalConnection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using Windows.ApplicationModel.DataTransfer;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

/// <summary>
/// A page-sized terminal: a <see cref="TermControl"/> whose shell process is started by a
/// <see cref="ConptyConnection"/>. See <see cref="TerminalSettings"/> for the appearance and
/// <see cref="AppKeyBindings"/> for the clipboard shortcuts.
/// </summary>
public sealed partial class TerminalExample : UserControl
{
    private TerminalSettings _settings = new();
    private TermControl? _terminal;
    private AppKeyBindings? _keyBindings;
    private ControlInteractivity? _interactivity;
    private ConptyConnection? _connection;

    public TerminalExample()
    {
        InitializeComponent();

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        ActualThemeChanged += OnActualThemeChanged;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (_terminal is not null)
        {
            return;
        }

        UpdateTheme();

        // The terminal draws through its own window handle, so the control and the ConPTY
        // connection both need the HWND of the window that owns them.
        ulong hWnd = (ulong)WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);

        var connectionSettings = ConptyConnection.CreateSettings(
            cmdline: "cmd.exe",
            startingDirectory: Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            startingTitle: string.Empty,
            reloadEnvironmentVariables: false,
            initialEnvironment: string.Empty,
            environmentOverrides: new Dictionary<string, string>(),
            rows: 25,
            columns: 100,
            guid: Guid.NewGuid(),
            profileGuid: Guid.NewGuid());

        _connection = new ConptyConnection();
        _connection.Initialize(connectionSettings);
        _connection.ReparentWindow(hWnd);

        _interactivity = new ControlInteractivity(_settings, _settings, _connection);
        _interactivity.Closed += OnInteractivityClosed;

        _terminal = new TermControl(_interactivity)
        {
            OwningHwnd = hWnd,
        };

        // The control asks its host to do the clipboard work instead of doing it itself.
        _terminal.WriteToClipboard += OnWriteToClipboard;
        _terminal.PasteFromClipboard += OnPasteFromClipboard;
        _terminal.OpenHyperlink += OnOpenHyperlink;

        // Without key bindings Ctrl+C / Ctrl+V would go straight to the shell.
        _keyBindings = new AppKeyBindings(_terminal);
        _terminal.KeyBindings(_keyBindings);

        TerminalHost.Children.Add(_terminal);
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        if (_terminal is not null)
        {
            // The TermControl and the ConPTY connection both outlive a simple Close() if
            // their event handlers still point back at this page. Detach everything so the
            // page and the terminal session can be collected after navigation.
            _terminal.WriteToClipboard -= OnWriteToClipboard;
            _terminal.PasteFromClipboard -= OnPasteFromClipboard;
            _terminal.OpenHyperlink -= OnOpenHyperlink;

            // TermControl holds IKeyBindings strongly; AppKeyBindings holds TermControl.
            // Drop the reverse edge first, otherwise Close() and _terminal = null still
            // leave the TermControl <-> AppKeyBindings cycle alive.
            _keyBindings?.Detach();
            _terminal.Close();
            _keyBindings = null;
            _terminal = null;
        }
        _settings = null!;
        _interactivity?.Closed -= OnInteractivityClosed;
        _interactivity = null;

        // TermControl.Close() owns closing the connection/core; dropping the fields lets
        // the terminal session and render resources go away with the page.
        _connection = null;
        TerminalHost.Children.Clear();
    }

    private void OnInteractivityClosed(object sender, object args)
    {
        _interactivity?.Closed -= OnInteractivityClosed;
        _interactivity = null;
    }

    private void OnActualThemeChanged(FrameworkElement sender, object args)
    {
        UpdateTheme();
        _terminal?.UpdateControlSettings(_settings);
    }

    private void UpdateTheme() => _settings.IsDark = ActualTheme != ElementTheme.Light;

    private static void OnWriteToClipboard(object sender, WriteToClipboardEventArgs args)
    {
        var dataPackage = new DataPackage();

        if (args.Plain is not null)
        {
            dataPackage.SetText(args.Plain);
        }

        if (args.Html is not null)
        {
            dataPackage.SetHtmlFormat(System.Text.Encoding.UTF8.GetString(args.Html));
        }

        if (args.Rtf is not null)
        {
            dataPackage.SetRtf(System.Text.Encoding.UTF8.GetString(args.Rtf));
        }

        Clipboard.SetContent(dataPackage);
    }

    private static void OnOpenHyperlink(object sender, OpenHyperlinkEventArgs args)
    {
        _ = Windows.System.Launcher.LaunchUriAsync(new Uri(args.Uri));
    }

    private static async void OnPasteFromClipboard(object sender, PasteFromClipboardEventArgs args)
    {
        try
        {
            var content = Clipboard.GetContent();

            if (content.Contains(StandardDataFormats.Text))
            {
                string text = await content.GetTextAsync();

                if (!string.IsNullOrEmpty(text))
                {
                    args.HandleClipboardData(text);
                }
            }
        }
        catch
        {
            // The clipboard can be locked by another process; paste is best-effort.
        }
    }
}
