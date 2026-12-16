namespace DotNetPerformanceLab.Core.Execution;

internal sealed record SourceSnapshot(string Sha256, string? Commit, bool Dirty, IReadOnlyList<SourceFileDigest> Files)
{
    private static readonly string[] BuildFiles =
        ["global.json", "NuGet.Config", "Directory.Build.props", "Directory.Build.targets", "Directory.Packages.props", "DotNetPerformanceLab.slnx"];

    public static async Task<SourceSnapshot> ReadAsync(string workspace, CancellationToken cancellationToken)
    {
        var files = await CapturedProcess.RunAsync("git", workspace,
            ["--no-optional-locks", "ls-files", "-z", "--cached", "--others", "--exclude-standard"], cancellationToken);
        var head = await CapturedProcess.RunAsync("git", workspace,
            ["--no-optional-locks", "rev-parse", "--verify", "--quiet", "HEAD"], cancellationToken);
        var status = await CapturedProcess.RunAsync("git", workspace,
            ["--no-optional-locks", "status", "--porcelain", "--untracked-files=normal"], cancellationToken);
        if (files.ExitCode != 0 || status.ExitCode != 0 || head.ExitCode is not (0 or 1))
        {
            throw new InvalidOperationException("Git could not identify the workspace source state.");
        }

        var digests = new List<SourceFileDigest>();
        foreach (var path in files.Output.Split('\0', StringSplitOptions.RemoveEmptyEntries)
            .Distinct(StringComparer.Ordinal).Where(IsMeasurementInput).Order(StringComparer.Ordinal))
        {
            var fullPath = Path.GetFullPath(path, workspace);
            if (!File.Exists(fullPath))
            {
                // A staged file can have been deleted in the worktree.
                continue;
            }

            cancellationToken.ThrowIfCancellationRequested();
            using var source = File.OpenRead(fullPath);
            digests.Add(new SourceFileDigest(path, Convert.ToHexStringLower(SHA256.HashData(source))));
        }

        if (digests.Count == 0)
        {
            throw new InvalidOperationException("No measurement source inputs were found in the worktree.");
        }

        var identity = string.Concat(digests.Select(file => $"{file.Path}\0{file.Sha256}\n"));
        return new SourceSnapshot(Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(identity))),
            head.ExitCode == 0 ? head.Output.Trim() : null, head.ExitCode != 0 || status.Output.Length > 0, digests.AsReadOnly());
    }

    private static bool IsMeasurementInput(string path)
    {
        if (BuildFiles.Contains(path, StringComparer.Ordinal))
        {
            return true;
        }

        return (path.StartsWith("src/", StringComparison.Ordinal) || path.StartsWith("benchmarks/", StringComparison.Ordinal)) &&
            (path.EndsWith(".cs", StringComparison.Ordinal) || path.EndsWith(".csproj", StringComparison.Ordinal) ||
            path.EndsWith("/packages.lock.json", StringComparison.Ordinal));
    }
}
