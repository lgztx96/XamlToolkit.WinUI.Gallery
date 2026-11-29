A **WinUI 3** build of `TermControl` — the terminal control from [Windows Terminal](https://github.com/microsoft/terminal) — packaged for the Windows App SDK. It is based on the Windows Terminal source around **v1.25.1171.0** and ships x64, x86 and ARM64 binaries.

It is a real terminal, not a text box drawing characters: the shell runs in a pseudoconsole (`ConPTY`) process, and the control renders what that process writes — colors, cursor shapes, selection, mouse reporting and full-screen console programs all work the way they do in Windows Terminal.

## Getting started

Add the package and build the control from code — its constructor takes settings and a connection, so it cannot be declared in XAML:

```csharp
using Microsoft.Terminal.Control;
using Microsoft.Terminal.TerminalConnection;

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

var terminal = new TermControl(settings, settings, connection) { OwningHwnd = hWnd };
TerminalHost.Children.Add(terminal);
```

The `rows` / `columns` passed to `CreateSettings` are only the starting size — from the first layout on, the control resizes the connection to fit itself.

## What the host has to provide

### Settings

The control has no appearance of its own. It asks an `IControlSettings` for everything, on every render frame, so the host implements that interface once and can hand the same object in as both the focused settings and the unfocused appearance. Because the control re-reads the colors while drawing, changing a property and calling `UpdateControlSettings(settings)` re-themes the terminal in place.

Every member of the interface must be implemented; there are no defaults on the settings object. `TerminalSettings.cs` next to this example is a complete, minimal implementation — a One Half Dark / One Half Light color scheme plus the rest of the members at their usual values.

### Connection

`ConptyConnection` starts the shell. `Initialize(settings)` spawns the process and `ReparentWindow(hWnd)` parents its console window to ours; the `cmdline`, `startingDirectory` and environment come from the settings struct. Any `ITerminalConnection` can be used instead — a serial port or an SSH session, for example.

### Window handle

The terminal renders through its own window handle hierarchy rather than through XAML, so `OwningHwnd` must be set to the HWND of the window that hosts the control, and the connection must be reparented to the same value. Without it the control has nothing to draw into.

### Clipboard and shortcuts

The control raises `WriteToClipboard` / `PasteFromClipboard` and leaves the data package to the host, so copying needs a handler on each. Key handling is separate: `KeyBindings(new AppKeyBindings(terminal))` is what turns `Ctrl+C` into "copy the selection" and `Ctrl+V` into a paste — with no bindings installed, both keys are simply sent to the shell. `AppKeyBindings.cs` next to this example keeps the usual Windows Terminal behaviour, including letting `Ctrl+C` through as `^C` when there is no selection.

### Lifetime

`Close()` ends the session and kills the shell process. This example calls it when the example is unloaded; a host that keeps terminals around (as tabs, say) calls it when a tab is closed instead.
