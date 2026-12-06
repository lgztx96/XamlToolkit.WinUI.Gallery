using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Windows.ApplicationModel.DataTransfer;
using Windows.Graphics;
using Windows.Storage;
using Windows.Storage.Pickers;
using WinRT;

namespace XamlToolkit.WinUI.Trace.Diagnostics;

/// <summary>
/// Window that combines the toolkit's live ETW object stream with managed heap snapshots collected
/// through dotnet-gcdump. The heap side targets a process selected from the list of attachable .NET
/// processes, so the same tool can watch any WinUI Gallery instance.
/// </summary>
public sealed partial class ToolkitTraceWindow : Window
{
    private enum HeapSortColumn
    {
        Type,
        Count,
        Bytes,
        Share,
        DeltaCount,
        DeltaBytes,
        Assembly,
    }

    private readonly ObservableCollection<ProcessItem> _processes = [];
    private readonly Dictionary<int, HeapSnapshot> _lastSnapshots = [];
    private readonly Dictionary<int, HeapSnapshot> _baselines = [];
    private readonly DispatcherTimer _processInfoTimer;

    private ToolkitTraceSession? _session;
    private ProcessItem? _selectedProcess;
    private HeapSnapshot? _currentSnapshot;
    private HeapSnapshot? _diffReference;
    private List<HeapObjectRow> _visibleRows = [];
    private int _totalRowCount;
    private string _filterText = string.Empty;
    private HeapSortColumn _sortColumn = HeapSortColumn.Bytes;
    private bool _sortDescending = true;
    private bool _refreshingProcesses;
    private CancellationTokenSource? _snapshotCancellation;
    private bool _isCapturing;

    public ToolkitTraceWindow()
    {
        InitializeComponent();

        ObjectsList.ItemsSource = Store.Objects;
        ProcessCombo.ItemsSource = _processes;

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(TraceTitleBar);
        AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
        AppWindow.Title = "XAML Toolkit Profiler";

        StateDot.Fill = ToolkitTraceVisuals.IdleBrush;
        UpdateLiveSummaries();
        UpdateHeapSummary();
        UpdateSortHeaders();
        UpdateHeapEmptyState();

        if (!Environment.IsPrivilegedProcess)
        {
            ShowNotice(new ToolkitTraceNotice(
                "Events come from the toolkit's own provider",
                "A real-time ETW session needs Administrator — this process is not elevated. Restart the app from an elevated prompt to listen.",
                ToolkitTraceNoticeKind.Informational));
        }

        _processInfoTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(2),
        };
        _processInfoTimer.Tick += OnProcessInfoTimerTick;

        Activated += OnFirstActivated;
        Closed += OnClosed;
    }

    public ToolkitTraceStore Store { get; } = new();

    private void OnFirstActivated(object sender, WindowActivatedEventArgs args)
    {
        Activated -= OnFirstActivated;

        FitToWorkArea();
        _processInfoTimer.Start();
        StartListening();
        _ = RefreshProcessesAsync();
    }

    private void FitToWorkArea()
    {
        DisplayArea area = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary);
        RectInt32 workArea = area.WorkArea;

        int width = Math.Min(1500, (int)(workArea.Width * 0.9));
        int height = Math.Min(950, (int)(workArea.Height * 0.9));
        int x = workArea.X + ((workArea.Width - width) / 2);
        int y = workArea.Y + ((workArea.Height - height) / 2);

        AppWindow.MoveAndResize(new RectInt32(x, y, width, height));
    }

    private void OnClosed(object sender, WindowEventArgs args)
    {
        Closed -= OnClosed;
        _processInfoTimer.Stop();
        _snapshotCancellation?.Cancel();

        if (_session is { } session)
        {
            session.StatusChanged -= OnStatusChanged;
            session.Notice -= OnNotice;
            session.Dispose();
            _session = null;
        }

        Store.Clear();
        ObjectsList.ItemsSource = null;
        ProcessCombo.ItemsSource = null;
    }

    [DynamicWindowsRuntimeCast(typeof(OverlappedPresenter))]
    private void OnAlwaysOnTopClick(object sender, RoutedEventArgs e)
    {
        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsAlwaysOnTop = AlwaysOnTopButton.IsChecked == true;
        }
    }

    // ---------------------------------------------------------------------
    // Target process selection
    // ---------------------------------------------------------------------

    private async void OnRefreshProcessesClick(object sender, RoutedEventArgs e)
    {
        await RefreshProcessesAsync();
    }

    private void OnRefreshProcessesAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        _ = RefreshProcessesAsync();
    }

    private async Task RefreshProcessesAsync()
    {
        if (_refreshingProcesses || _isCapturing)
        {
            return;
        }

        _refreshingProcesses = true;
        RefreshProcessesButton.IsEnabled = false;
        StatusText.Text = "Listing attachable .NET processes…";

        try
        {
            IReadOnlyList<ProcessItem> items = await DotnetGcdump.ListProcessesAsync(CancellationToken.None);
            int? previousProcessId = _selectedProcess?.ProcessId;

            _processes.Clear();
            foreach (ProcessItem item in items)
            {
                _processes.Add(item);
            }

            ProcessItem? selection =
                (previousProcessId is int pid ? _processes.FirstOrDefault(p => p.ProcessId == pid) : null)
                ?? _processes.FirstOrDefault(static p => p.Name.Contains("XamlToolkit.WinUI.Trace", StringComparison.OrdinalIgnoreCase))
                ?? _processes.FirstOrDefault(static p => p.HasVisibleWindow);

            // Keep the current target at the top so reopening the picker always shows it, even when
            // the built-in selected-item scroll does not kick in for the custom item template.
            if (selection is not null && _processes.Remove(selection))
            {
                _processes.Insert(0, selection);
            }

            ProcessCombo.SelectedItem = selection;
            ApplySelectedProcess();

            StatusText.Text = _processes.Count switch
            {
                0 => "No attachable .NET processes found.",
                1 => "1 attachable .NET process found.",
                _ => $"{_processes.Count} attachable .NET processes found.",
            };
        }
        catch (Exception ex)
        {
            StatusText.Text = "Could not list processes.";
            ShowNotice(new ToolkitTraceNotice("Process list", ex.Message, ToolkitTraceNoticeKind.Error));
        }
        finally
        {
            _refreshingProcesses = false;
            RefreshProcessesButton.IsEnabled = true;
        }
    }

    private void OnProcessSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_refreshingProcesses)
        {
            return;
        }

        ApplySelectedProcess();
    }

    private void ApplySelectedProcess()
    {
        _selectedProcess = ProcessCombo.SelectedItem as ProcessItem;
        UpdateProcessDetail();

        if (_selectedProcess is not null &&
            _lastSnapshots.TryGetValue(_selectedProcess.ProcessId, out HeapSnapshot? snapshot))
        {
            ShowSnapshot(snapshot);
            return;
        }

        _currentSnapshot = null;
        _diffReference = null;
        RawReportBox.Text = string.Empty;
        DumpPathText.Text = "—";
        OpenDumpFolderButton.IsEnabled = false;
        CopyReportButton.IsEnabled = false;

        RebuildHeapRows();
        UpdateHeapSummary();
    }

    private void OnProcessInfoTimerTick(object? sender, object e)
    {
        UpdateProcessMemory();
    }

    private void UpdateProcessDetail()
    {
        if (_selectedProcess is not { } process)
        {
            ProcessDetailText.Text = "No process selected.";
            ProcessMemoryValue.Text = "—";
            return;
        }

        string title = string.IsNullOrWhiteSpace(process.WindowTitle) ? string.Empty : $" · {process.WindowTitle}";
        ProcessDetailText.Text = $"{process.Name} · PID {process.ProcessId}{title}";
        UpdateProcessMemory();
    }

    private void UpdateProcessMemory()
    {
        if (_selectedProcess is not { } selected)
        {
            ProcessMemoryValue.Text = "—";
            return;
        }

        try
        {
            using Process process = Process.GetProcessById(selected.ProcessId);
            process.Refresh();

            ProcessMemoryValue.Text = HeapFormat.Bytes(process.PrivateMemorySize64);
            string title = string.IsNullOrWhiteSpace(selected.WindowTitle) ? string.Empty : $" · {selected.WindowTitle}";
            ProcessDetailText.Text =
                $"{selected.Name} · PID {selected.ProcessId} · {HeapFormat.Bytes(process.WorkingSet64)} working set{title}";
        }
        catch
        {
            ProcessMemoryValue.Text = "—";
            ProcessDetailText.Text = $"{selected.Name} · PID {selected.ProcessId} · process not available";
        }
    }

    // ---------------------------------------------------------------------
    // Heap snapshot capture
    // ---------------------------------------------------------------------

    private async void OnCaptureClick(object sender, RoutedEventArgs e)
    {
        await CaptureSnapshotAsync();
    }

    private void OnCaptureAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        _ = CaptureSnapshotAsync();
    }

    private async Task CaptureSnapshotAsync()
    {
        if (_isCapturing)
        {
            return;
        }

        if (_selectedProcess is not { } target)
        {
            ShowNotice(new ToolkitTraceNotice(
                "Heap snapshot",
                "Select a target process before capturing a snapshot.",
                ToolkitTraceNoticeKind.Warning));
            return;
        }

        string dumpDirectory = Path.Combine(Path.GetTempPath(), "XamlToolkitTrace");
        Directory.CreateDirectory(dumpDirectory);

        string dumpPath = Path.Combine(
            dumpDirectory,
            $"gcdump-{target.ProcessId}-{DateTime.Now:yyyyMMdd-HHmmss}.gcdump");

        _snapshotCancellation = new CancellationTokenSource();
        CancellationToken cancellationToken = _snapshotCancellation.Token;
        var stopwatch = Stopwatch.StartNew();

        SetCaptureBusy(true);
        StatusText.Text = $"Collecting GC dump from {target.Name} (PID {target.ProcessId})…";

        try
        {
            ToolResult collect = await DotnetGcdump.RunAsync(
                cancellationToken,
                TimeSpan.FromMinutes(2),
                "collect",
                "-p",
                target.ProcessId.ToString(CultureInfo.InvariantCulture),
                "-o",
                dumpPath);

            if (!collect.Success)
            {
                throw new InvalidOperationException(
                    $"dotnet-gcdump collect failed (exit {collect.ExitCode}).{Environment.NewLine}{collect.CombinedOutput}".Trim());
            }

            StatusText.Text = "Analyzing heap report…";

            ToolResult report = await DotnetGcdump.RunAsync(
                cancellationToken,
                TimeSpan.FromMinutes(2),
                "report",
                dumpPath);

            if (!report.Success)
            {
                throw new InvalidOperationException(
                    $"dotnet-gcdump report failed (exit {report.ExitCode}).{Environment.NewLine}{report.CombinedOutput}".Trim());
            }

            HeapSnapshot snapshot = HeapReportParser.Parse(
                report.Output,
                target.ProcessId,
                target.Name,
                dumpPath,
                stopwatch.Elapsed);

            HeapSnapshot? previous = _lastSnapshots.TryGetValue(target.ProcessId, out HeapSnapshot? last)
                ? last
                : null;

            // Only one level of history is needed for the diff. Drop older links so the raw report
            // strings of every snapshot ever taken do not accumulate for the lifetime of the tool.
            if (previous is not null)
            {
                previous.Previous = null;
            }

            snapshot.Previous = previous;
            _lastSnapshots[target.ProcessId] = snapshot;

            ShowSnapshot(snapshot);

            StatusText.Text =
                $"Snapshot captured in {snapshot.DurationText} · {snapshot.TotalBytesText} · {snapshot.TotalObjectsText} objects.";
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            StatusText.Text = "Snapshot cancelled.";
        }
        catch (Exception ex)
        {
            StatusText.Text = "Heap snapshot failed.";
            ShowNotice(new ToolkitTraceNotice("Heap snapshot", ex.Message, ToolkitTraceNoticeKind.Error));
        }
        finally
        {
            SetCaptureBusy(false);
            _snapshotCancellation.Dispose();
            _snapshotCancellation = null;
        }
    }

    private void OnCancelClick(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "Cancelling snapshot…";
        _snapshotCancellation?.Cancel();
    }

    private void SetCaptureBusy(bool busy)
    {
        _isCapturing = busy;

        CaptureButton.IsEnabled = !busy;
        RefreshProcessesButton.IsEnabled = !busy;
        ProcessCombo.IsEnabled = !busy;
        CaptureProgress.IsActive = busy;
        CaptureProgress.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
        CancelButton.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
        ExportButton.IsEnabled = !busy && _visibleRows.Count > 0;

        UpdateHeapSummary();
    }

    private void ShowSnapshot(HeapSnapshot snapshot)
    {
        _currentSnapshot = snapshot;
        _diffReference = ResolveDiffReference(snapshot);

        RawReportBox.Text = snapshot.RawReport;
        DumpPathText.Text = snapshot.DumpPath;
        OpenDumpFolderButton.IsEnabled = File.Exists(snapshot.DumpPath);
        CopyReportButton.IsEnabled = !string.IsNullOrEmpty(snapshot.RawReport);

        RebuildHeapRows();
        UpdateHeapSummary();
    }

    private HeapSnapshot? ResolveDiffReference(HeapSnapshot snapshot)
    {
        if (_baselines.TryGetValue(snapshot.ProcessId, out HeapSnapshot? baseline))
        {
            return baseline;
        }

        return snapshot.Previous;
    }

    // ---------------------------------------------------------------------
    // Heap table
    // ---------------------------------------------------------------------

    private void RebuildHeapRows()
    {
        if (_currentSnapshot is not { } snapshot)
        {
            _visibleRows = [];
            _totalRowCount = 0;
            HeapList.ItemsSource = null;
            UpdateHeapShownText();
            UpdateHeapEmptyState();
            UpdateDetails();
            return;
        }

        HeapSnapshot? reference = _diffReference;
        Dictionary<(string TypeName, string Assembly), HeapTypeStat> current =
            snapshot.Types.ToDictionary(static t => (t.TypeName, t.Assembly));

        Dictionary<(string TypeName, string Assembly), HeapTypeStat>? baseline = reference?.Types
            .ToDictionary(static t => (t.TypeName, t.Assembly));

        var keys = new HashSet<(string TypeName, string Assembly)>(current.Keys);
        if (baseline is not null)
        {
            keys.UnionWith(baseline.Keys);
        }

        var rows = new List<HeapObjectRow>(keys.Count);
        _totalRowCount = keys.Count;

        foreach ((string typeName, string assembly) in keys)
        {
            current.TryGetValue((typeName, assembly), out HeapTypeStat? now);

            HeapTypeStat? before = null;
            if (baseline is not null)
            {
                baseline.TryGetValue((typeName, assembly), out before);
            }

            long count = now?.Count ?? 0;
            long bytes = now?.Bytes ?? 0;
            long deltaCount = reference is null ? 0 : count - (before?.Count ?? 0);
            long deltaBytes = reference is null ? 0 : bytes - (before?.Bytes ?? 0);
            double share = snapshot.TotalBytes > 0 ? bytes * 100d / snapshot.TotalBytes : 0d;

            rows.Add(new HeapObjectRow(
                typeName,
                assembly,
                count,
                bytes,
                share,
                deltaCount,
                deltaBytes,
                reference is not null));
        }

        IEnumerable<HeapObjectRow> filtered = rows;
        if (!string.IsNullOrWhiteSpace(_filterText))
        {
            string filter = _filterText;
            filtered = filtered.Where(row =>
                row.TypeName.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                row.Assembly.Contains(filter, StringComparison.OrdinalIgnoreCase));
        }

        var selected = HeapList.SelectedItem as HeapObjectRow;
        _visibleRows = SortRows(filtered).ToList();

        HeapList.ItemsSource = _visibleRows;

        if (selected is not null)
        {
            HeapList.SelectedItem = _visibleRows.FirstOrDefault(
                row => row.TypeName == selected.TypeName && row.Assembly == selected.Assembly);
        }

        UpdateHeapShownText();
        UpdateHeapEmptyState();
        UpdateDetails();
        UpdateSortHeaders();
        ExportButton.IsEnabled = !_isCapturing && _visibleRows.Count > 0;
    }

    private IEnumerable<HeapObjectRow> SortRows(IEnumerable<HeapObjectRow> rows)
    {
        return _sortColumn switch
        {
            HeapSortColumn.Type => _sortDescending
                ? rows.OrderByDescending(static r => r.TypeName, StringComparer.OrdinalIgnoreCase)
                : rows.OrderBy(static r => r.TypeName, StringComparer.OrdinalIgnoreCase),
            HeapSortColumn.Count => _sortDescending
                ? rows.OrderByDescending(static r => r.Count).ThenByDescending(static r => r.Bytes)
                : rows.OrderBy(static r => r.Count).ThenBy(static r => r.Bytes),
            HeapSortColumn.Share => _sortDescending
                ? rows.OrderByDescending(static r => r.SharePercent).ThenByDescending(static r => r.Bytes)
                : rows.OrderBy(static r => r.SharePercent).ThenBy(static r => r.Bytes),
            HeapSortColumn.DeltaCount => _sortDescending
                ? rows.OrderByDescending(static r => r.DeltaCount).ThenByDescending(static r => r.DeltaBytes)
                : rows.OrderBy(static r => r.DeltaCount).ThenBy(static r => r.DeltaBytes),
            HeapSortColumn.DeltaBytes => _sortDescending
                ? rows.OrderByDescending(static r => r.DeltaBytes).ThenByDescending(static r => r.DeltaCount)
                : rows.OrderBy(static r => r.DeltaBytes).ThenBy(static r => r.DeltaCount),
            HeapSortColumn.Assembly => _sortDescending
                ? rows.OrderByDescending(static r => r.AssemblyText, StringComparer.OrdinalIgnoreCase)
                    .ThenByDescending(static r => r.Bytes)
                : rows.OrderBy(static r => r.AssemblyText, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(static r => r.Bytes),
            _ => _sortDescending
                ? rows.OrderByDescending(static r => r.Bytes).ThenByDescending(static r => r.Count)
                : rows.OrderBy(static r => r.Bytes).ThenBy(static r => r.Count),
        };
    }

    private void OnHeapHeaderClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string tag } ||
            !Enum.TryParse(tag, ignoreCase: true, out HeapSortColumn column))
        {
            return;
        }

        if (_sortColumn == column)
        {
            _sortDescending = !_sortDescending;
        }
        else
        {
            _sortColumn = column;
            _sortDescending = column is not (HeapSortColumn.Type or HeapSortColumn.Assembly);
        }

        RebuildHeapRows();
    }

    private void OnFilterTextChanged(object sender, TextChangedEventArgs e)
    {
        _filterText = FilterBox.Text.Trim();
        RebuildHeapRows();
    }

    private void UpdateSortHeaders()
    {
        string Suffix(HeapSortColumn column) =>
            _sortColumn == column ? (_sortDescending ? " ▼" : " ▲") : string.Empty;

        SortTypeHeader.Content = "Type" + Suffix(HeapSortColumn.Type);
        SortCountHeader.Content = "Count" + Suffix(HeapSortColumn.Count);
        SortBytesHeader.Content = "Bytes" + Suffix(HeapSortColumn.Bytes);
        SortShareHeader.Content = "Share" + Suffix(HeapSortColumn.Share);
        SortDeltaCountHeader.Content = "Δ Count" + Suffix(HeapSortColumn.DeltaCount);
        SortDeltaBytesHeader.Content = "Δ Bytes" + Suffix(HeapSortColumn.DeltaBytes);
        SortAssemblyHeader.Content = "Assembly" + Suffix(HeapSortColumn.Assembly);
    }

    private void UpdateHeapSummary()
    {
        if (_currentSnapshot is not { } snapshot)
        {
            HeapBytesValue.Text = "—";
            HeapObjectsValue.Text = "—";
            HeapTypesValue.Text = "—";
            DiffValue.Text = "—";
            SnapshotInfoText.Text = "Capture a heap snapshot to inspect managed objects.";
            SetBaselineButton.IsEnabled = false;
            ClearBaselineButton.IsEnabled = false;
            UpdateProcessMemory();
            return;
        }

        HeapBytesValue.Text = snapshot.TotalBytesText;
        HeapObjectsValue.Text = snapshot.TotalObjectsText;
        HeapTypesValue.Text = snapshot.Types.Count.ToString("N0");

        if (_diffReference is null)
        {
            DiffValue.Text = "—";
        }
        else
        {
            bool isBaseline = _baselines.TryGetValue(snapshot.ProcessId, out HeapSnapshot? baseline) &&
                ReferenceEquals(baseline, _diffReference);
            DiffValue.Text = $"{(isBaseline ? "baseline" : "previous")} {_diffReference.TimestampText}";
        }

        SnapshotInfoText.Text =
            $"{snapshot.TimestampText} · {snapshot.TotalBytesText} · {snapshot.TotalObjectsText} objects · captured in {snapshot.DurationText}";

        SetBaselineButton.IsEnabled = !_isCapturing;
        ClearBaselineButton.IsEnabled = !_isCapturing && _baselines.ContainsKey(snapshot.ProcessId);
        UpdateProcessMemory();
    }

    private void UpdateHeapShownText()
    {
        if (_currentSnapshot is not { } snapshot)
        {
            HeapShownText.Text = "No snapshot";
            return;
        }

        bool hasReference = _diffReference is not null;
        int total = hasReference ? _totalRowCount : snapshot.Types.Count;

        if (_visibleRows.Count == total)
        {
            HeapShownText.Text = hasReference
                ? $"{total:N0} rows · {snapshot.Types.Count:N0} current"
                : $"{total:N0} types";
            return;
        }

        HeapShownText.Text = $"{_visibleRows.Count:N0} of {total:N0} {(hasReference ? "rows" : "types")}";
    }

    private void UpdateHeapEmptyState()
    {
        if (_currentSnapshot is null)
        {
            HeapEmptyPanel.Visibility = Visibility.Visible;
            HeapEmptyTitle.Text = "No heap snapshot";
            HeapEmptyDescription.Text =
                "Select a process and capture a snapshot. Collection forces a GC first, so only surviving objects are reported.";
            return;
        }

        if (_visibleRows.Count == 0)
        {
            HeapEmptyPanel.Visibility = Visibility.Visible;
            HeapEmptyTitle.Text = string.IsNullOrWhiteSpace(_filterText) ? "No object types" : "No matching types";
            HeapEmptyDescription.Text = string.IsNullOrWhiteSpace(_filterText)
                ? "The snapshot did not contain any managed object rows."
                : "Try a different filter.";
            return;
        }

        HeapEmptyPanel.Visibility = Visibility.Collapsed;
    }

    // ---------------------------------------------------------------------
    // Details and baseline
    // ---------------------------------------------------------------------

    private void OnHeapListSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateDetails();
    }

    private void UpdateDetails()
    {
        if (HeapList.SelectedItem is not HeapObjectRow row)
        {
            DetailScroll.Visibility = Visibility.Collapsed;
            DetailEmptyPanel.Visibility = Visibility.Visible;
            return;
        }

        DetailEmptyPanel.Visibility = Visibility.Collapsed;
        DetailScroll.Visibility = Visibility.Visible;

        DetailTypeBox.Text = row.TypeName;
        DetailAssemblyText.Text = row.AssemblyText;
        DetailCountText.Text = row.CountText;
        DetailBytesText.Text = row.BytesText;
        DetailAverageText.Text = row.AverageText;
        DetailShareText.Text = row.ShareText;
        DetailDeltaCountText.Text = row.HasDelta ? (row.DeltaCount == 0 ? "0" : row.DeltaCountText) : "—";
        DetailDeltaBytesText.Text = row.HasDelta ? (row.DeltaBytes == 0 ? "0 B" : row.DeltaBytesText) : "—";
        DetailDeltaCountText.Foreground = row.DeltaCountBrush;
        DetailDeltaBytesText.Foreground = row.DeltaBytesBrush;
    }

    private void OnSetBaselineClick(object sender, RoutedEventArgs e)
    {
        if (_currentSnapshot is not { } snapshot)
        {
            return;
        }

        _baselines[snapshot.ProcessId] = snapshot;
        _diffReference = snapshot;
        RebuildHeapRows();
        UpdateHeapSummary();
        StatusText.Text = $"Baseline set to the snapshot from {snapshot.TimestampText}.";
    }

    private void OnClearBaselineClick(object sender, RoutedEventArgs e)
    {
        if (_selectedProcess is not { } process || !_baselines.Remove(process.ProcessId))
        {
            return;
        }

        _diffReference = _currentSnapshot?.Previous;
        RebuildHeapRows();
        UpdateHeapSummary();
        StatusText.Text = "Baseline cleared; diffing against the previous snapshot.";
    }

    private void OnCopyTypeClick(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(DetailTypeBox.Text))
        {
            return;
        }

        try
        {
            var package = new DataPackage();
            package.SetText(DetailTypeBox.Text);
            Clipboard.SetContent(package);
            StatusText.Text = "Type name copied to the clipboard.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Could not copy: {ex.Message}";
        }
    }

    // ---------------------------------------------------------------------
    // Export, dump file and raw report
    // ---------------------------------------------------------------------

    private async void OnExportClick(object sender, RoutedEventArgs e)
    {
        await ExportAsync();
    }

    private void OnExportAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        _ = ExportAsync();
    }

    private async Task ExportAsync()
    {
        if (_visibleRows.Count == 0)
        {
            return;
        }

        try
        {
            var picker = new FileSavePicker
            {
                SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
                SuggestedFileName = $"heap-{_selectedProcess?.ProcessId ?? 0}-{DateTime.Now:yyyyMMdd-HHmmss}",
            };
            picker.FileTypeChoices.Add("CSV", new List<string> { ".csv" });

            WinRT.Interop.InitializeWithWindow.Initialize(
                picker,
                WinRT.Interop.WindowNative.GetWindowHandle(this));

            StorageFile? file = await picker.PickSaveFileAsync();
            if (file is null)
            {
                return;
            }

            var csv = new StringBuilder();
            csv.AppendLine("Type,Assembly,Count,Bytes,SharePercent,DeltaCount,DeltaBytes");

            foreach (HeapObjectRow row in _visibleRows)
            {
                csv.AppendLine(string.Join(
                    ',',
                    CsvField(row.TypeName),
                    CsvField(row.AssemblyText),
                    row.Count.ToString(CultureInfo.InvariantCulture),
                    row.Bytes.ToString(CultureInfo.InvariantCulture),
                    row.SharePercent.ToString("0.####", CultureInfo.InvariantCulture),
                    row.DeltaCount.ToString(CultureInfo.InvariantCulture),
                    row.DeltaBytes.ToString(CultureInfo.InvariantCulture)));
            }

            await FileIO.WriteTextAsync(file, csv.ToString());
            StatusText.Text = $"Exported {_visibleRows.Count:N0} rows to {file.Name}.";
        }
        catch (Exception ex)
        {
            ShowNotice(new ToolkitTraceNotice("Export", ex.Message, ToolkitTraceNoticeKind.Error));
        }
    }

    private static string CsvField(string value) => $"\"{value.Replace("\"", "\"\"")}\"";

    private void OnOpenDumpFolderClick(object sender, RoutedEventArgs e)
    {
        if (_currentSnapshot is not { } snapshot || !File.Exists(snapshot.DumpPath))
        {
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo("explorer.exe")
            {
                UseShellExecute = true,
                Arguments = $"/select,\"{snapshot.DumpPath}\"",
            });
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Could not open the dump folder: {ex.Message}";
        }
    }

    private void OnCopyReportClick(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(RawReportBox.Text))
        {
            return;
        }

        try
        {
            var package = new DataPackage();
            package.SetText(RawReportBox.Text);
            Clipboard.SetContent(package);
            StatusText.Text = "Raw report copied to the clipboard.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Could not copy: {ex.Message}";
        }
    }

    // ---------------------------------------------------------------------
    // Live ETW objects
    // ---------------------------------------------------------------------

    private void OnListenClick(object sender, RoutedEventArgs e)
    {
        if (_session is { IsRunning: true })
        {
            StopListening();
        }
        else
        {
            StartListening();
        }
    }

    private void StartListening()
    {
        _session ??= new ToolkitTraceSession(
            OnBatch,
            DispatcherQueue);

        _session.StatusChanged += OnStatusChanged;
        _session.Notice += OnNotice;
        _session.Start();

        // A failed start (no Administrator) leaves a dead session behind; drop it so the button retries.
        if (!_session.IsRunning)
        {
            _session.StatusChanged -= OnStatusChanged;
            _session.Notice -= OnNotice;
            _session.Dispose();
            _session = null;
        }

        SetListeningVisual(_session is { IsRunning: true });
    }

    private void StopListening()
    {
        if (_session is null)
        {
            return;
        }

        _session.StatusChanged -= OnStatusChanged;
        _session.Notice -= OnNotice;
        _session.Dispose();
        _session = null;

        StatusText.Text = "Session stopped.";
        SetListeningVisual(false);
    }

    private void OnCopyProviderClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var package = new DataPackage();
            package.SetText($"{ToolkitTraceSession.ProviderName} {{{ToolkitTraceSession.ProviderGuid:D}}}");
            Clipboard.SetContent(package);

            StatusText.Text = "Provider name and GUID copied to the clipboard.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Could not copy: {ex.Message}";
        }
    }

    private void OnStatusChanged(string message) => StatusText.Text = message;

    private void OnNotice(ToolkitTraceNotice notice)
    {
        // Notices arrive from the UI thread when starting/stopping and from the ETW thread on a
        // processing error, so always marshal.
        DispatcherQueue.TryEnqueue(() => ShowNotice(notice));
    }

    private void ShowNotice(ToolkitTraceNotice notice)
    {
        NoticeBar.Severity = notice.Kind switch
        {
            ToolkitTraceNoticeKind.Warning => InfoBarSeverity.Warning,
            ToolkitTraceNoticeKind.Error => InfoBarSeverity.Error,
            _ => InfoBarSeverity.Informational,
        };
        NoticeBar.Title = notice.Title;
        NoticeBar.Message = notice.Message;
        NoticeBar.IsOpen = true;
    }

    /// <summary>Runs on the UI thread; the session did the batching and marshalling already.</summary>
    private void OnBatch(IReadOnlyList<ToolkitTraceEntry> batch)
    {
        Store.Apply(batch);
        UpdateLiveSummaries();
    }

    private void SetListeningVisual(bool listening)
    {
        StateDot.Fill = listening ? ToolkitTraceVisuals.ListeningBrush : ToolkitTraceVisuals.IdleBrush;
        StateText.Text = listening ? "Listening" : "Stopped";
        ListenButton.Content = listening ? "Stop" : "Start";
        AutomationProperties.SetName(ListenButton, listening ? "Stop listening" : "Start listening");

        UpdateLiveSummaries();
    }

    private void UpdateLiveSummaries()
    {
        EventCountText.Text = $"Events: {Store.EventCount}";
        LiveSummaryText.Text = Store.Objects.Count == 0 ? "none" : $"{Store.Objects.Count:N0} alive";
        LiveEmptyPanel.Visibility = Store.Objects.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }
}