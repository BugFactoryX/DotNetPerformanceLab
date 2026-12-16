namespace DotNetPerformanceLab.Core.Results;

internal sealed record BenchmarkManifest(
    int SchemaVersion,
    string RunId,
    string BenchmarkId,
    string DataRecipe,
    string Profile,
    string Status,
    DateTimeOffset StartedUtc,
    DateTimeOffset EndedUtc,
    SourceSnapshot? Source,
    string? SourceSha256AfterRun,
    BenchmarkEnvironment? Environment,
    int? HostExitCode,
    string? Message);
