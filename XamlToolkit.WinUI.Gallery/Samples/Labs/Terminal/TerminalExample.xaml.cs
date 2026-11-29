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
    private readonly TerminalSettings _settings = new();
    private TermControl? _terminal;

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

        var connection = new ConptyConnection();
        connection.Initialize(connectionSettings);
        connection.ReparentWindow(hWnd);

        _terminal = new TermControl(_settings, _settings, connection)
        {
            OwningHwnd = hWnd,
        };

        // The control asks its host to do the clipboard work instead of doing it itself.
        _terminal.WriteToClipboard += OnWriteToClipboard;
        _terminal.PasteFromClipboard += OnPasteFromClipboard;
        _terminal.OpenHyperlink += (_, args) =>
            _ = Windows.System.Launcher.LaunchUriAsync(new Uri(args.Uri));

        // Without key bindings Ctrl+C / Ctrl+V would go straight to the shell.
        _terminal.KeyBindings(new AppKeyBindings(_terminal));

        TerminalHost.Children.Add(_terminal);
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        _terminal?.Close();
        _terminal = null;
        TerminalHost.Children.Clear();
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
