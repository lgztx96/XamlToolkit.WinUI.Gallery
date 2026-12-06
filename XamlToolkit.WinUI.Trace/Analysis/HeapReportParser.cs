using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace XamlToolkit.WinUI.Trace.Diagnostics;

/// <summary>
/// Turns the text produced by <c>dotnet-gcdump report</c> into rows. The report is a fixed-width
/// table, so this is deliberately tolerant: unknown lines are skipped and the totals are recomputed
/// from the rows if the header summary is missing.
/// </summary>
internal static partial class HeapReportParser
{
    [GeneratedRegex(@"^\s*(\d[\d,]*)\s+(\d[\d,]*)\s+(.+?)\s*$", RegexOptions.Compiled)]
    private static partial Regex RowRegex { get; }

    [GeneratedRegex(@"\s*\[([^\[\]]+\.(?:dll|exe))\]\s*$", RegexOptions.IgnoreCase | RegexOptions.Compiled, "zh-CN")]
    private static partial Regex AssemblyRegex { get; }

    [GeneratedRegex(@"\s*\(Bytes > [^)]*\)\s*$", RegexOptions.Compiled)]
    private static partial Regex SizeAnnotationRegex { get; }

    [GeneratedRegex(@"^\s*([\d,]+)\s+GC Heap bytes\s*$", RegexOptions.Compiled)]
    private static partial Regex TotalBytesRegex { get; }

    [GeneratedRegex(@"^\s*([\d,]+)\s+GC Heap objects\s*$", RegexOptions.Compiled)]
    private static partial Regex TotalObjectsRegex { get; }

    public static HeapSnapshot Parse(
        string report,
        int processId,
        string processName,
        string dumpPath,
        TimeSpan duration)
    {
        long totalBytes = 0;
        long totalObjects = 0;
        var byType = new Dictionary<(string Type, string Assembly), HeapTypeStat>();
        bool inTable = false;

        foreach (string rawLine in report.Split('\n'))
        {
            string line = rawLine.TrimEnd('\r');

            if (TotalBytesRegex.Match(line) is { Success: true } bytesMatch)
            {
                totalBytes = ParseLong(bytesMatch.Groups[1].Value);
                continue;
            }

            if (TotalObjectsRegex.Match(line) is { Success: true } objectsMatch)
            {
                totalObjects = ParseLong(objectsMatch.Groups[1].Value);
                continue;
            }

            if (!inTable)
            {
                inTable = line.TrimStart().StartsWith("Object Bytes", StringComparison.Ordinal);
                continue;
            }

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var row = RowRegex.Match(line);
            if (!row.Success)
            {
                continue;
            }

            long bytes = ParseLong(row.Groups[1].Value);
            long count = ParseLong(row.Groups[2].Value);
            string rest = row.Groups[3].Value.Trim();

            string assembly = string.Empty;
            var assemblyMatch = AssemblyRegex.Match(rest);
            if (assemblyMatch.Success)
            {
                assembly = assemblyMatch.Groups[1].Value;
                rest = rest[..assemblyMatch.Index].Trim();
            }

            rest = SizeAnnotationRegex.Replace(rest, string.Empty).Trim();
            if (rest.Length == 0)
            {
                continue;
            }

            var key = (rest, assembly);
            if (byType.TryGetValue(key, out var existing))
            {
                byType[key] = new HeapTypeStat(rest, assembly, existing.Count + count, existing.Bytes + bytes);
            }
            else
            {
                byType[key] = new HeapTypeStat(rest, assembly, count, bytes);
            }
        }

        var types = byType.Values
            .OrderByDescending(static t => t.Bytes)
            .ThenByDescending(static t => t.Count)
            .ThenBy(static t => t.TypeName, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (totalBytes == 0)
        {
            totalBytes = types.Sum(static t => t.Bytes);
        }

        if (totalObjects == 0)
        {
            totalObjects = types.Sum(static t => t.Count);
        }

        return new HeapSnapshot(
            processId,
            processName,
            DateTime.Now,
            totalBytes,
            totalObjects,
            types,
            dumpPath,
            report,
            duration);
    }

    private static long ParseLong(string text) =>
        long.TryParse(text.Replace(",", string.Empty), NumberStyles.None, CultureInfo.InvariantCulture, out long value)
            ? value
            : 0;
}