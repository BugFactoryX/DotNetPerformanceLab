namespace DotNetPerformanceLab.Core.Execution;

public static class BenchmarkLauncher
{
    private const string ProjectPath = "benchmarks/DotNetPerformanceLab.Benchmarks.Micro/DotNetPerformanceLab.Benchmarks.Micro.csproj";
    private static readonly TimeSpan SmokeTimeout = TimeSpan.FromMinutes(8);
    private static readonly TimeSpan StandardTimeout = TimeSpan.FromMinutes(30);

    public static async Task<BenchmarkRunOutcome> RunAsync(BenchmarkDescriptor benchmark, BenchmarkProfile profile,
        string? workspacePath, CancellationToken cancellationToken)
    {
        if (benchmark.Scenario is not { } scenario)
        {
            return new BenchmarkRunOutcome(ExitCode.InvalidInvocation, "failed", null, "The benchmark has no registered runner.");
        }

        try
        {
            var workspace = FindWorkspace(workspacePath);
            if (workspace is null)
            {
                return new BenchmarkRunOutcome(ExitCode.MissingPrerequisite, "failed", null,
                    "Specify --workspace with a built DotNetPerformanceLab repository.");
            }

            var artifacts = Directory.CreateDirectory(Path.Combine(workspace, "artifacts")).FullName;
            using var lease = new FileStream(Path.Combine(artifacts, "benchmark.lock"),
                FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            return await ExecuteAsync(benchmark, scenario, profile, workspace, artifacts, cancellationToken);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return new BenchmarkRunOutcome(ExitCode.ExecutionFailed, "failed", null, exception.Message);
        }
    }

    private static async Task<BenchmarkRunOutcome> ExecuteAsync(BenchmarkDescriptor benchmark, BenchmarkScenario scenario,
        BenchmarkProfile profile, string workspace, string artifacts, CancellationToken cancellationToken)
    {
        var started = DateTimeOffset.UtcNow;
        var runId = FormattableString.Invariant($"{started:yyyyMMddTHHmmssfffZ}-{Guid.NewGuid():N}");
        var profileName = profile == BenchmarkProfile.Standard ? "standard" : "smoke";
        var runs = Path.Combine(artifacts, profile == BenchmarkProfile.Standard ? "runs" : "verification/benchmarks");
        var finalDirectory = Path.Combine(runs, runId);
        var pendingDirectory = Directory.CreateDirectory(Path.Combine(runs, $".{runId}.pending")).FullName;
        var rawDirectory = Directory.CreateDirectory(Path.Combine(pendingDirectory, "raw")).FullName;
        using var deadline = new CancellationTokenSource(profile == BenchmarkProfile.Standard ? StandardTimeout : SmokeTimeout);
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(deadline.Token, cancellationToken);
        var token = stop.Token;
        var state = "failed";
        var code = ExitCode.ExecutionFailed;
        SourceSnapshot? before = null;
        SourceSnapshot? after = null;
        BenchmarkResults? results = null;
        int? hostExitCode = null;
        string? message = null;

        try
        {
            before = await SourceSnapshot.ReadAsync(workspace, token);
            var dotnet = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet";
            var runnerProject = Path.Combine(workspace, ProjectPath);
            CapturedProcess process;
            try
            {
                process = await CapturedProcess.RunAsync(dotnet, workspace,
                    ["run", "--project", runnerProject, "--configuration", "Release", "--no-restore", "--",
                        "--measure", benchmark.Id, profileName, pendingDirectory], token);
            }
            catch (CapturedProcessCancellation exception)
            {
                WriteHostLogs(rawDirectory, exception.Output, exception.Error);
                throw;
            }

            hostExitCode = process.ExitCode;
            WriteHostLogs(rawDirectory, process.Output, process.Error);
            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException($"The benchmark host exited with code {process.ExitCode}. See the raw logs.");
            }

            after = await SourceSnapshot.ReadAsync(workspace, token);
            if (before.Sha256 != after.Sha256 || before.Commit != after.Commit)
            {
                throw new InvalidOperationException("The source changed during measurement.");
            }

            results = BenchmarkArtifact.ReadResults(pendingDirectory, scenario.Groups, profile, scenario.Measurement);
            code = ExitCode.Success;
            state = "completed";
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            var cancelled = cancellationToken.IsCancellationRequested;
            code = cancelled ? ExitCode.Cancelled : ExitCode.TimedOut;
            state = cancelled ? "cancelled" : "timed-out";
            message = cancelled ? "The benchmark was cancelled." : "The benchmark exceeded its time limit.";
        }
        catch (Win32Exception exception)
        {
            code = ExitCode.MissingPrerequisite;
            message = exception.Message;
        }
        catch (Exception exception) when (exception is IOException or InvalidOperationException or InvalidDataException or JsonException or UnauthorizedAccessException)
        {
            message = exception.Message;
        }

        var manifest = new BenchmarkManifest(1, runId, benchmark.Id, scenario.DataRecipe, profileName, state,
            started, DateTimeOffset.UtcNow, before, after?.Sha256, results?.Environment, hostExitCode, message);
        try
        {
            await BenchmarkArtifact.FinalizeAsync(pendingDirectory, finalDirectory, manifest, results);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return new BenchmarkRunOutcome(ExitCode.ExecutionFailed, "failed", pendingDirectory,
                $"Could not finalize the benchmark bundle. {exception.Message}");
        }

        return new BenchmarkRunOutcome(code, state, finalDirectory, message) { Results = results };
    }

    private static void WriteHostLogs(string directory, string output, string error)
    {
        File.WriteAllText(Path.Combine(directory, "process.stdout.log"), output);
        File.WriteAllText(Path.Combine(directory, "process.stderr.log"), error);
    }

    private static string? FindWorkspace(string? workspacePath)
    {
        if (workspacePath is not null)
        {
            var fullPath = Path.GetFullPath(workspacePath);
            return IsWorkspace(fullPath) ? fullPath : null;
        }

        for (var directory = new DirectoryInfo(Environment.CurrentDirectory); directory is not null; directory = directory.Parent)
        {
            if (IsWorkspace(directory.FullName))
            {
                return directory.FullName;
            }
        }

        return null;
    }

    private static bool IsWorkspace(string directory)
    {
        return File.Exists(Path.Combine(directory, "DotNetPerformanceLab.slnx")) &&
            File.Exists(Path.Combine(directory, "global.json")) &&
            File.Exists(Path.Combine(directory, ProjectPath));
    }
}
