using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.Session;
using Microsoft.UI.Dispatching;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

namespace XamlToolkit.WinUI.Gallery.Diagnostics;

/// <summary>How loudly a notice should be shown.</summary>
public enum ToolkitTraceNoticeKind
{
    Informational,
    Warning,
    Error
}

/// <summary>Something the user has to know about, shown in the window's InfoBar.</summary>
public sealed record ToolkitTraceNotice(string Title, string Message, ToolkitTraceNoticeKind Kind);

/// <summary>
/// Real-time ETW listener for the toolkit's own provider (XamlToolkit-WinUI-Profiler, see
/// Diagnostics/ToolkitProfilerTracing.h in the toolkit repo), following the same method as the
/// WinUI XAML Profiler: subscribe with the TraceEvent library, snapshot every event on the ETW
/// pump thread, and hand batches to the UI thread.
///
/// A real-time ETW session needs Administrator, so <see cref="Start"/> reports that as a notice
/// instead of throwing when it is missing.
/// </summary>
public sealed partial class ToolkitTraceSession(
    Action<IReadOnlyList<ToolkitTraceEntry>> onBatch,
    DispatcherQueue dispatcherQueue,
    int targetProcessId = 0) : IDisposable
{
    /// <summary>Must match the GUID in the toolkit's Diagnostics/ToolkitProfilerTracing.h.</summary>
    public static readonly Guid ProviderGuid = new("099ac36f-e0dd-4795-bc1e-852aa54ef08f");

    public const string ProviderName = "XamlToolkit-WinUI-Profiler";

    private const string SessionName = "XamlToolkitTraceSession";

    // Events can arrive faster than the UI can absorb them one by one, so they are queued on the
    // ETW thread and drained in periodic bursts: many mutations per layout pass, one dispatcher hop.
    private const int FlushIntervalMs = 50;
    private const int MaxBatchSize = 500;
    private readonly ConcurrentQueue<ToolkitTraceEntry> _pending = new();

    private TraceEventSession? _session;
    private ETWTraceEventSource? _source;
    private Thread? _processingThread;
    private Timer? _flushTimer;
    private int _flushScheduled;    // 0 = no drain in flight, 1 = one queued on the dispatcher
    private bool _isRunning;

    public event Action<string>? StatusChanged;

    /// <summary>Warnings and errors, for the InfoBar; safe to handle on the UI thread.</summary>
    public event Action<ToolkitTraceNotice>? Notice;

    public bool IsRunning => _isRunning;

    /// <summary>
    /// Narrows (or clears) the process filter while the session runs. 0 captures every process;
    /// only events processed after the call are affected.
    /// </summary>
    public void SetTargetProcess(int processId) => targetProcessId = processId;

    public void Start()
    {
        if (_isRunning)
        {
            return;
        }

        try
        {
            // A previous run that crashed leaves its session behind and the name is taken.
            try { TraceEventSession.GetActiveSession(SessionName)?.Stop(); } catch { }

            _session = new TraceEventSession(SessionName)
            {
                StopOnDispose = true
            };

            _session.EnableProvider(ProviderGuid, TraceEventLevel.Verbose);

            _source = _session.Source;
            _source.Dynamic.All += OnEvent;

            _processingThread = new Thread(() =>
            {
                try
                {
                    _source.Process();
                }
                catch (Exception ex)
                {
                    dispatcherQueue.TryEnqueue(() => Notice?.Invoke(new ToolkitTraceNotice(
                        "ETW processing error",
                        ex.Message,
                        ToolkitTraceNoticeKind.Error)));
                }
            })
            {
                IsBackground = true,
                Name = "ETW-ToolkitTrace-Listener"
            };

            _isRunning = true;
            _processingThread.Start();

            _flushTimer = new Timer(_ => ScheduleFlush(), null, FlushIntervalMs, FlushIntervalMs);

            var scope = targetProcessId != 0 ? $"this process ({targetProcessId})" : "all processes";
            StatusChanged?.Invoke($"Listening on {ProviderName} — {scope}.");
        }
        // Only a non-elevated process gets told to elevate; an elevated one gets the real error,
        // because elevation is demonstrably not the problem there.
        catch (UnauthorizedAccessException) when (!Environment.IsPrivilegedProcess)
        {
            Notice?.Invoke(new ToolkitTraceNotice(
                "Administrator required",
                "A real-time ETW session needs elevation. Close the Gallery, start it from an elevated prompt, then click Start listening again.",
                ToolkitTraceNoticeKind.Warning));
        }
        catch (Exception ex)
        {
            Notice?.Invoke(new ToolkitTraceNotice("Could not start the ETW session", ex.Message, ToolkitTraceNoticeKind.Error));
        }
    }

    public void Stop()
    {
        if (!_isRunning)
        {
            return;
        }

        _isRunning = false;

        _flushTimer?.Dispose();
        _flushTimer = null;

        _session?.Stop();
        _processingThread?.Join(2000);

        // Final drain so whatever arrived just before the stop still reaches the window.
        ScheduleFlush();

        StatusChanged?.Invoke("Session stopped.");
    }

    private void OnEvent(TraceEvent evt)
    {
        if (targetProcessId != 0 && evt.ProcessID != targetProcessId)
        {
            return;
        }

        // The TraceEvent instance and its payload buffer are recycled the moment this callback
        // returns, so the values have to be copied HERE, on the ETW thread. Reading evt.PayloadValue
        // later from a dispatcher lambda would dereference freed memory.
        string name;
        string[] fieldNames;
        object?[] fieldValues;

        try
        {
            name = evt.EventName;
            fieldNames = evt.PayloadNames ?? Array.Empty<string>();
            fieldValues = new object?[fieldNames.Length];

            for (int i = 0; i < fieldNames.Length; i++)
            {
                try { fieldValues[i] = evt.PayloadValue(i); }
                catch { fieldValues[i] = null; }
            }
        }
        catch
        {
            // Without metadata there is nothing sensible to show.
            return;
        }

        _pending.Enqueue(new ToolkitTraceEntry(DateTime.Now, evt.ProcessID, name, fieldNames, fieldValues));
    }

    /// <summary>Queues at most one pending drain on the UI thread at a time.</summary>
    private void ScheduleFlush()
    {
        if (_pending.IsEmpty || Interlocked.Exchange(ref _flushScheduled, 1) == 1)
        {
            return;
        }

        dispatcherQueue.TryEnqueue(() =>
        {
            try { FlushPending(); }
            finally { Interlocked.Exchange(ref _flushScheduled, 0); }
        });
    }

    private void FlushPending()
    {
        List<ToolkitTraceEntry>? batch = null;

        while (batch is null || batch.Count < MaxBatchSize)
        {
            if (!_pending.TryDequeue(out var entry))
            {
                break;
            }

            (batch ??= new List<ToolkitTraceEntry>()).Add(entry);
        }

        if (batch is { Count: > 0 })
        {
            onBatch(batch);
        }
    }

    public void Dispose()
    {
        Stop();
        _source?.Dispose();
        _session?.Dispose();
    }
}
