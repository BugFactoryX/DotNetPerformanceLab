namespace DotNetPerformanceLab.Core.Execution;

internal sealed record CapturedProcess(int ExitCode, string Output, string Error)
{
    public ProcessReadiness? Readiness { get; init; }

    public static async Task<CapturedProcess> RunAsync(string executable, string directory,
        IReadOnlyList<string> arguments, CancellationToken cancellationToken,
        IReadOnlyDictionary<string, string>? environment = null, ReadinessHandshake? handshake = null)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var startInfo = new ProcessStartInfo
        {
            FileName = executable,
            WorkingDirectory = directory,
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        startInfo.Environment["GIT_OPTIONAL_LOCKS"] = "0";
        if (environment is not null)
        {
            foreach (var (name, value) in environment)
            {
                startInfo.Environment[name] = value;
            }
        }

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        var started = handshake is null ? 0 : Stopwatch.GetTimestamp();
        using var child = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"Could not start {executable}.");
        var error = child.StandardError.ReadToEndAsync();
        Task<string>? output = null;
        var startupOutput = new StringBuilder();
        ProcessReadiness? readiness = null;
        try
        {
            if (handshake is not null)
            {
                while (await child.StandardOutput.ReadLineAsync(cancellationToken) is { } line)
                {
                    var elapsed = Stopwatch.GetElapsedTime(started).TotalNanoseconds;
                    startupOutput.Append(line).Append('\n');
                    if (!line.StartsWith(handshake.Prefix, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    child.Refresh();
                    readiness = new ProcessReadiness(elapsed, child.TotalProcessorTime.TotalNanoseconds, child.WorkingSet64);
                    await child.StandardInput.WriteLineAsync(handshake.Response.AsMemory(), cancellationToken);
                    break;
                }
            }

            child.StandardInput.Close();
            output = child.StandardOutput.ReadToEndAsync();
            await child.WaitForExitAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            if (!child.HasExited)
            {
                try
                {
                    child.Kill(entireProcessTree: true);
                }
                catch (InvalidOperationException) when (child.HasExited)
                {
                    // The child exited while cancellation was being applied.
                }
            }

            await child.WaitForExitAsync(CancellationToken.None);
            var streams = await Task.WhenAll(output ?? child.StandardOutput.ReadToEndAsync(), error);
            if (exception is OperationCanceledException && cancellationToken.IsCancellationRequested)
            {
                throw new CapturedProcessCancellation(startupOutput.ToString() + streams[0], streams[1], cancellationToken);
            }

            throw;
        }

        var completedStreams = await Task.WhenAll(output, error);
        return new CapturedProcess(child.ExitCode, startupOutput.ToString() + completedStreams[0], completedStreams[1])
        {
            Readiness = readiness
        };
    }
}
