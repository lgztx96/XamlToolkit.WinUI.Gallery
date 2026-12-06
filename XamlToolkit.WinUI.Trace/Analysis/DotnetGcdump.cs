using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace XamlToolkit.WinUI.Trace.Diagnostics;

internal readonly record struct ToolResult(int ExitCode, string Output, string Error)
{
    public bool Success => ExitCode == 0;

    public string CombinedOutput => string.IsNullOrEmpty(Error) ? Output : Output + Environment.NewLine + Error;
}

/// <summary>
/// Thin wrapper around <c>dotnet-gcdump</c>: resolve the tool, list attachable processes, run a
/// command with a timeout, and kill it if the user cancels.
/// </summary>
internal static partial class DotnetGcdump
{
    [GeneratedRegex(@"^\s*(\d+)\s+(\S+)", RegexOptions.Compiled)]
    private static partial Regex ProcessLineRegex { get; }

    public static string ToolPath { get; } = ResolveToolPath();

    public static async Task<IReadOnlyList<ProcessItem>> ListProcessesAsync(CancellationToken cancellationToken)
    {
        ToolResult result = await RunAsync(cancellationToken, TimeSpan.FromSeconds(30), "ps");
        if (!result.Success)
        {
            throw new InvalidOperationException($"dotnet-gcdump ps failed (exit {result.ExitCode}).{Environment.NewLine}{result.CombinedOutput}".Trim());
        }

        var processes = new List<ProcessItem>();
        var seen = new HashSet<int>();

        foreach (string rawLine in result.Output.Split('\n'))
        {
            var match = ProcessLineRegex.Match(rawLine);
            if (!match.Success ||
                !int.TryParse(match.Groups[1].Value, out int pid) ||
                pid == Environment.ProcessId ||
                !seen.Add(pid))
            {
                continue;
            }

            string name = match.Groups[2].Value;
            string title = string.Empty;
            bool hasWindow = false;

            try
            {
                using var process = Process.GetProcessById(pid);
                process.Refresh();
                title = process.MainWindowTitle ?? string.Empty;
                hasWindow = process.MainWindowHandle != IntPtr.Zero;
            }
            catch
            {
                // The process may have exited between ps and GetProcessById, or be protected.
            }

            processes.Add(new ProcessItem(pid, name, title, hasWindow));
        }

        return processes
            .OrderByDescending(static p => p.HasVisibleWindow)
            .ThenByDescending(static p => p.HasWindow)
            .ThenBy(static p => p.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(static p => p.ProcessId)
            .ToList();
    }

    public static async Task<ToolResult> RunAsync(
        CancellationToken cancellationToken,
        TimeSpan timeout,
        params string[] arguments)
    {
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        linked.CancelAfter(timeout);

        var startInfo = new ProcessStartInfo(ToolPath)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };

        foreach (string argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = new Process { StartInfo = startInfo };
        if (!process.Start())
        {
            throw new InvalidOperationException($"Could not start {ToolPath}.");
        }

        Task<string> outputTask = process.StandardOutput.ReadToEndAsync(linked.Token);
        Task<string> errorTask = process.StandardError.ReadToEndAsync(linked.Token);

        try
        {
            await process.WaitForExitAsync(linked.Token);
        }
        catch (OperationCanceledException)
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch
            {
                // Already exited.
            }

            if (!cancellationToken.IsCancellationRequested)
            {
                throw new TimeoutException($"{Path.GetFileName(ToolPath)} timed out after {timeout.TotalSeconds:0} seconds.");
            }

            throw;
        }

        string output = await outputTask;
        string error = await errorTask;
        return new ToolResult(process.ExitCode, output, error);
    }

    private static string ResolveToolPath()
    {
        string candidate = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".dotnet",
            "tools",
            "dotnet-gcdump.exe");

        return File.Exists(candidate) ? candidate : "dotnet-gcdump";
    }
}