namespace DotNetPerformanceLab.CliTests;

internal sealed record ApplicationProcess(int ExitCode, string Output, string Error)
{
    private static readonly TimeSpan ProcessTimeout = TimeSpan.FromSeconds(30);

    public static async Task<ApplicationProcess> RunAsync(string assemblyName, params string[] arguments)
    {
        var workingDirectory = Directory.CreateTempSubdirectory("DotNetPerformanceLab smoke ő ");
        try
        {
            var assemblyPath = Path.Combine(AppContext.BaseDirectory, $"{assemblyName}.dll");
            var startInfo = new ProcessStartInfo
            {
                FileName = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet",
                WorkingDirectory = workingDirectory.FullName,
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };
            startInfo.Environment["GITHUB_ACTIONS"] = "true";
            startInfo.Environment["TERM"] = "xterm-256color";
            startInfo.ArgumentList.Add(assemblyPath);
            foreach (var argument in arguments)
            {
                startInfo.ArgumentList.Add(argument);
            }

            using var child = Process.Start(startInfo)
                ?? throw new InvalidOperationException($"Could not start {assemblyName}.");
            child.StandardInput.Close();
            var output = child.StandardOutput.ReadToEndAsync();
            var error = child.StandardError.ReadToEndAsync();
            using var deadline = new CancellationTokenSource(ProcessTimeout);
            try
            {
                await child.WaitForExitAsync(deadline.Token);
            }
            catch (OperationCanceledException) when (deadline.IsCancellationRequested)
            {
                if (!child.HasExited)
                {
                    child.Kill(entireProcessTree: true);
                }

                await child.WaitForExitAsync();
                await Task.WhenAll(output, error);
                throw new TimeoutException($"{assemblyName} exceeded the smoke test timeout.");
            }

            return new ApplicationProcess(child.ExitCode, await output, await error);
        }
        finally
        {
            workingDirectory.Delete();
        }
    }
}
