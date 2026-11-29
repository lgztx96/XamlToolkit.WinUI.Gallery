using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace XamlToolkit.WinUI.Gallery.Diagnostics;

/// <summary>One line in the objects table: an instance that has not been destroyed yet.</summary>
[WinRT.GeneratedBindableCustomProperty]
public sealed partial class ToolkitTraceObjectRow(string objectName, ulong instance) : ObservableObject
{
    private string _lastThread = string.Empty;

    public string Object { get; } = objectName;

    public string Instance { get; } = $"0x{instance:X}";

    public string LastThread
    {
        get => _lastThread;
        set => SetProperty(ref _lastThread, value);
    }
}

/// <summary>
/// Everything the window shows: the instances that are still alive, rebuilt only from the event
/// stream — the same "the UI is a pure function of the capture" shape the WinUI XAML Profiler uses.
/// Lives on the UI thread.
/// </summary>
public sealed class ToolkitTraceStore
{
    private readonly Dictionary<(string Name, ulong Instance), ToolkitTraceObjectRow> _objectsByInstance = new();

    public ObservableCollection<ToolkitTraceObjectRow> Objects { get; } = [];

    /// <summary>Events applied since the window opened; the status bar's liveness count.</summary>
    public long EventCount { get; private set; }

    public void Apply(IReadOnlyList<ToolkitTraceEntry> batch)
    {
        foreach (var entry in batch)
        {
            ApplyOne(entry);
        }
    }

    private void ApplyOne(ToolkitTraceEntry entry)
    {
        EventCount++;

        ulong instance = entry.U64("Instance");

        if (instance != 0)
        {
            UpdateObjectRow(entry.Name, entry.Text("Object"), instance, entry.I32("ThreadId"));
        }
    }

    /// <summary>
    /// Keeps the table equal to "what is alive right now": a destroy takes the instance's row out on
    /// the spot, so a row that is still listed is a row nothing has released.
    /// </summary>
    private void UpdateObjectRow(string eventName, string objectName, ulong instance, int threadId)
    {
        var key = (objectName, instance);

        if (string.Equals(eventName, "ObjectDestroyed", StringComparison.OrdinalIgnoreCase))
        {
            if (_objectsByInstance.Remove(key, out var gone))
            {
                Objects.Remove(gone);
            }

            return;
        }

        if (!_objectsByInstance.TryGetValue(key, out var row))
        {
            row = new ToolkitTraceObjectRow(objectName, instance);
            _objectsByInstance.Add(key, row);
            Objects.Add(row);
        }

        row.LastThread = threadId == 0 ? string.Empty : threadId.ToString();
    }
}
