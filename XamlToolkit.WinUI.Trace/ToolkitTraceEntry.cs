using System;

namespace XamlToolkit.WinUI.Trace.Diagnostics;

/// <summary>
/// One already-copied ETW event: the event name plus the payload that was snapshotted on the ETW
/// pump thread. Everything here is managed state, so it stays valid long after the callback
/// returned (see <see cref="ToolkitTraceSession"/> for why that matters).
///
/// Field access is by name and tolerates missing or mistyped slots, so a toolkit event that grows
/// new fields (or an event this window has never heard of) never throws its way out of a handler.
/// Note that TraceLogging uint64 values arrive as <see cref="long"/>.
/// </summary>
public sealed class ToolkitTraceEntry(DateTime timestamp, int processId, string name, string[] fieldNames, object?[] fieldValues)
{
    public DateTime Timestamp { get; } = timestamp;

    public int ProcessId { get; } = processId;

    public string Name { get; } = name;

    public string[] FieldNames => fieldNames;

    public object? Value(string field)
    {
        for (int i = 0; i < fieldNames.Length; i++)
        {
            if (string.Equals(fieldNames[i], field, StringComparison.OrdinalIgnoreCase))
            {
                return i < fieldValues.Length ? fieldValues[i] : null;
            }
        }

        return null;
    }

    /// <summary>Wide and ANSI strings both arrive as <see cref="string"/>; anything else is formatted.</summary>
    public string Text(string field) => Value(field)?.ToString() ?? string.Empty;

    public ulong U64(string field)
    {
        var value = Value(field);
        if (value is null)
        {
            return 0;
        }

        try { return unchecked((ulong)Convert.ToInt64(value)); }
        catch { return 0; }
    }

    public long I64(string field)
    {
        var value = Value(field);
        if (value is null)
        {
            return 0;
        }

        try { return Convert.ToInt64(value); }
        catch { return 0; }
    }

    public int I32(string field)
    {
        var value = Value(field);
        if (value is null)
        {
            return 0;
        }

        try { return Convert.ToInt32(value); }
        catch { return 0; }
    }
}
