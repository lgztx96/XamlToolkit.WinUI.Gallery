using System;

namespace XamlToolkit.WinUI.Gallery.Diagnostics;

/// <summary>
/// One already-copied ETW event: the event name plus the payload that was snapshotted on the ETW
/// pump thread. Everything here is managed state, so it stays valid long after the callback
/// returned (see <see cref="ToolkitTraceSession"/> for why that matters).
///
/// Field access is by name and tolerates missing or mistyped slots, so a toolkit event that grows
/// new fields (or an event this window has never heard of) never throws its way out of a handler.
/// Note that TraceLogging uint64 values arrive as <see cref="long"/>.
/// </summary>
public sealed class ToolkitTraceEntry
{
    private readonly string[] _fieldNames;
    private readonly object?[] _fieldValues;

    public ToolkitTraceEntry(DateTime timestamp, int processId, string name, string[] fieldNames, object?[] fieldValues)
    {
        Timestamp = timestamp;
        ProcessId = processId;
        Name = name;
        _fieldNames = fieldNames;
        _fieldValues = fieldValues;
    }

    public DateTime Timestamp { get; }

    public int ProcessId { get; }

    public string Name { get; }

    public string[] FieldNames => _fieldNames;

    public object? Value(string field)
    {
        for (int i = 0; i < _fieldNames.Length; i++)
        {
            if (string.Equals(_fieldNames[i], field, StringComparison.OrdinalIgnoreCase))
            {
                return i < _fieldValues.Length ? _fieldValues[i] : null;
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
