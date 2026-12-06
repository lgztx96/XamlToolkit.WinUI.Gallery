using System;

namespace XamlToolkit.WinUI.Trace.Diagnostics;

/// <summary>Shared formatting for the heap views so every number reads the same way.</summary>
internal static class HeapFormat
{
    public static string Bytes(long bytes)
    {
        double value = Math.Abs((double)bytes);
        string sign = bytes < 0 ? "-" : string.Empty;

        if (value >= 1024d * 1024d * 1024d)
        {
            return $"{sign}{value / (1024d * 1024d * 1024d):0.##} GB";
        }

        if (value >= 1024d * 1024d)
        {
            return $"{sign}{value / (1024d * 1024d):0.##} MB";
        }

        if (value >= 1024d)
        {
            return $"{sign}{value / 1024d:0.##} KB";
        }

        return $"{bytes:N0} B";
    }

    public static string SignedBytes(long bytes)
    {
        if (bytes == 0)
        {
            return "0 B";
        }

        return (bytes > 0 ? "+" : "-") + Bytes(Math.Abs(bytes));
    }

    public static string Count(long count) => count.ToString("N0");

    public static string SignedCount(long count) => count > 0 ? $"+{count:N0}" : count.ToString("N0");
}