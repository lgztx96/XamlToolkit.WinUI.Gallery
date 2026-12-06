using System;

namespace XamlToolkit.WinUI.Trace.Diagnostics;

/// <summary>
/// One attachable process in the target picker. Built from <c>dotnet-gcdump ps</c>, so the list
/// only contains processes a managed heap dump can actually be collected from.
/// </summary>
[WinRT.GeneratedBindableCustomProperty]
public sealed partial class ProcessItem
{
    public ProcessItem(int processId, string name, string windowTitle, bool hasWindow)
    {
        ProcessId = processId;
        Name = name;
        WindowTitle = windowTitle;
        HasWindow = hasWindow;
    }

    public int ProcessId { get; }

    public string Name { get; }

    public string WindowTitle { get; }

    public bool HasWindow { get; }

    public bool HasVisibleWindow => HasWindow && !string.IsNullOrWhiteSpace(WindowTitle);

    public string PidText => ProcessId.ToString();

    public string DisplayName => $"{Name} (PID {ProcessId})";

    public string Subtitle => string.IsNullOrWhiteSpace(WindowTitle)
        ? $"PID {ProcessId}"
        : $"PID {ProcessId} · {WindowTitle}";

    // Windowed processes stand out from background services in the picker.
    public string Glyph => HasWindow ? "\uE7B8" : "\uE756";
}