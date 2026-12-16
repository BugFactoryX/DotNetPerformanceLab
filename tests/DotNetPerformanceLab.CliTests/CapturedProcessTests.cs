namespace DotNetPerformanceLab.CliTests;

public sealed class CapturedProcessTests
{
    [Fact]
    public async Task CancellationPreservesChildOutputAndError()
    {
        var directory = Directory.CreateTempSubdirectory("DotNetPerformanceLab child ");
        try
        {
            var windows = OperatingSystem.IsWindows();
            var executable = windows ? "powershell.exe" : "sh";
            string[] arguments = windows
                ? ["-NoProfile", "-NonInteractive", "-Command", """
                    [Console]::WriteLine('partial-output')
                    [Console]::Error.WriteLine('partial-error')
                    New-Item -ItemType File -Path ready | Out-Null
                    Start-Sleep -Seconds 30
                    """]
                : ["-c", "echo partial-output; echo partial-error >&2; touch ready; exec sleep 30"];
            using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            var process = CapturedProcess.RunAsync(executable, directory.FullName, arguments, cancellation.Token);

            var readyFile = Path.Combine(directory.FullName, "ready");
            while (!File.Exists(readyFile) && !process.IsCompleted)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(25));
            }

            cancellation.Cancel();
            var exception = await Assert.ThrowsAsync<CapturedProcessCancellation>(() => process);

            Assert.True(File.Exists(readyFile));
            Assert.Contains("partial-output", exception.Output, StringComparison.Ordinal);
            Assert.Contains("partial-error", exception.Error, StringComparison.Ordinal);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
