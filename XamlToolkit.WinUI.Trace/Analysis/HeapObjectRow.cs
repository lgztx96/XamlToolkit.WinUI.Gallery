using Microsoft.UI.Xaml.Media;

namespace XamlToolkit.WinUI.Trace.Diagnostics;

/// <summary>
/// One row in the heap table. Deltas are zero and <see cref="HasDelta"/> is false when there is
/// no baseline/previous snapshot to compare against.
/// </summary>
[WinRT.GeneratedBindableCustomProperty]
public sealed partial class HeapObjectRow
{
    public HeapObjectRow(
        string typeName,
        string assembly,
        long count,
        long bytes,
        double sharePercent,
        long deltaCount,
        long deltaBytes,
        bool hasDelta)
    {
        TypeName = typeName;
        Assembly = assembly;
        Count = count;
        Bytes = bytes;
        SharePercent = sharePercent;
        DeltaCount = deltaCount;
        DeltaBytes = deltaBytes;
        HasDelta = hasDelta;
    }

    public string TypeName { get; }

    public string Assembly { get; }

    public long Count { get; }

    public long Bytes { get; }

    public double SharePercent { get; }

    public long DeltaCount { get; }

    public long DeltaBytes { get; }

    public bool HasDelta { get; }

    public string CountText => HeapFormat.Count(Count);

    public string BytesText => HeapFormat.Bytes(Bytes);

    public string ShareText => $"{SharePercent:0.00}%";

    // Width of the inline share bar (the Share column is 80 px wide).
    public double ShareBarWidth => System.Math.Clamp(SharePercent, 0d, 100d) * 0.68;

    public string AverageText => Count > 0 ? HeapFormat.Bytes(Bytes / Count) : "-";

    public string DeltaCountText => HasDelta && DeltaCount != 0 ? HeapFormat.SignedCount(DeltaCount) : string.Empty;

    public string DeltaBytesText => HasDelta && DeltaBytes != 0 ? HeapFormat.SignedBytes(DeltaBytes) : string.Empty;

    // Rows that only exist in the baseline were released by this snapshot; keep them visible but
    // muted so a drop is as easy to spot as a growth.
    public double RowOpacity => HasDelta && Count == 0 && Bytes == 0 ? 0.55 : 1.0;

    public Brush DeltaCountBrush => DeltaBrush(DeltaCount);

    public Brush DeltaBytesBrush => DeltaBrush(DeltaBytes);

    public string AssemblyText => string.IsNullOrEmpty(Assembly) ? "-" : Assembly;

    private static Brush DeltaBrush(long delta) => delta switch
    {
        > 0 => ToolkitTraceVisuals.IncreaseBrush,
        < 0 => ToolkitTraceVisuals.DecreaseBrush,
        _ => ToolkitTraceVisuals.NeutralBrush,
    };
}