namespace DotNetPerformanceLab.Core.Execution;

public sealed record BenchmarkRunOutcome(ExitCode Code, string Status, string? ArtifactDirectory, string? Message);
