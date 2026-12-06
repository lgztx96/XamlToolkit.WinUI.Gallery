using System;
using System.Collections.Generic;

namespace XamlToolkit.WinUI.Trace.Diagnostics;

/// <summary>One aggregated row from the gcdump report: everything of one type in the heap.</summary>
public sealed class HeapTypeStat
{
    public HeapTypeStat(string typeName, string assembly, long count, long bytes)
    {
        TypeName = typeName;
        Assembly = assembly;
        Count = count;
        Bytes = bytes;
    }

    public string TypeName { get; }

    public string Assembly { get; }

    public long Count { get; }

    public long Bytes { get; }
}

/// <summary>
/// The result of one GC + gcdump capture. Kept in memory (with its dump path) so switching back to
/// a process restores the last view, and so the next capture can be diffed against it.
/// </summary>
public sealed class HeapSnapshot
{
    public HeapSnapshot(
        int processId,
        string processName,
        DateTime timestamp,
        long totalBytes,
        long totalObjects,
        IReadOnlyList<HeapTypeStat> types,
        string dumpPath,
        string rawReport,
        TimeSpan duration)
    {
        ProcessId = processId;
        ProcessName = processName;
        Timestamp = timestamp;
        TotalBytes = totalBytes;
        TotalObjects = totalObjects;
        Types = types;
        DumpPath = dumpPath;
        RawReport = rawReport;
        Duration = duration;
    }

    public int ProcessId { get; }

    public string ProcessName { get; }

    public DateTime Timestamp { get; }

    public long TotalBytes { get; }

    public long TotalObjects { get; }

    public IReadOnlyList<HeapTypeStat> Types { get; }

    public string DumpPath { get; }

    public string RawReport { get; }

    public TimeSpan Duration { get; }

    /// <summary>The snapshot captured immediately before this one for the same process.</summary>
    public HeapSnapshot? Previous { get; set; }

    public string TimestampText => Timestamp.ToString("HH:mm:ss");

    public string TotalBytesText => HeapFormat.Bytes(TotalBytes);

    public string TotalObjectsText => HeapFormat.Count(TotalObjects);

    public string DurationText => $"{Duration.TotalSeconds:0.0}s";
}