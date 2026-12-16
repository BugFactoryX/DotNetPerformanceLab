namespace DotNetPerformanceLab.Cli.Commands;

internal static class CliApplication
{
    private const string Help = """
        DotNetPerformanceLab CLI

        Commands
          list [--format text|json]         List registered benchmarks.
          categories [--format text|json]   List categories with registered benchmark counts.
          show <id>                         Describe a registered benchmark.
          docs <id>                         Print the packaged guide path.
          demo <id>                         Show behavior with a small input.
          run <id> [--profile smoke|standard] [--workspace <path>]
                                            Run a benchmark in the source workspace.
          help                              Show this help.
          --help                            Show this help.
        """;

    public static async Task<ExitCode> RunAsync(string[] args, BenchmarkCatalog catalog, TextWriter output,
        TextWriter error, CancellationToken cancellationToken)
    {
        switch (args)
        {
            case [] or ["help"] or ["--help"]:
                output.WriteLine(Help);
                return ExitCode.Success;
            case ["list", "--format", "json"]:
                output.WriteLine(JsonSerializer.Serialize(catalog.Benchmarks, JsonSerializerOptions.Web));
                return ExitCode.Success;
            case ["list"] or ["list", "--format", "text"]:
                if (catalog.Benchmarks.Count == 0)
                {
                    output.WriteLine("No benchmarks registered.");
                }

                foreach (var benchmark in catalog.Benchmarks)
                {
                    output.WriteLine($"{benchmark.Id}  {benchmark.Name}");
                }

                return ExitCode.Success;
            case ["categories", "--format", "json"]:
                output.WriteLine(JsonSerializer.Serialize(catalog.GetCategorySummaries(), JsonSerializerOptions.Web));
                return ExitCode.Success;
            case ["categories"] or ["categories", "--format", "text"]:
                foreach (var category in catalog.GetCategorySummaries())
                {
                    output.WriteLine(FormattableString.Invariant($"{category.Id}  {category.Name}  ({category.RegisteredBenchmarks} registered)"));
                }

                return ExitCode.Success;
            case ["show", var id] when catalog.Find(id) is { Scenario: { } scenario } benchmark:
                output.WriteLine($"{benchmark.Id}  {benchmark.Name}");
                output.WriteLine($"Guide: {scenario.GuidePath}");
                foreach (var group in scenario.Groups)
                {
                    output.WriteLine($"{group.Name} ({group.OperationUnit})");
                }

                return ExitCode.Success;
            case ["docs", var id] when catalog.Find(id) is { } benchmark:
                if (BenchmarkGuide.Locate(benchmark) is { } guide)
                {
                    output.WriteLine(guide);
                    return ExitCode.Success;
                }

                error.WriteLine("The packaged benchmark guide is unavailable.");
                return ExitCode.MissingPrerequisite;
            case ["demo", var id] when catalog.Find(id)?.Scenario is { } scenario:
                try
                {
                    var demonstration = await scenario.DemonstrateAsync(cancellationToken);
                    output.WriteLine("Demonstration");
                    output.WriteLine(demonstration);
                    return ExitCode.Success;
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    error.WriteLine("The demonstration was cancelled.");
                    return ExitCode.Cancelled;
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    error.WriteLine($"The demonstration could not access its files. {exception.Message}");
                    return ExitCode.ExecutionFailed;
                }
            case ["run", var id, ..] when catalog.Find(id) is { } benchmark && ReadRunOptions(args) is { } options:
                var result = await BenchmarkLauncher.RunAsync(benchmark, options.Profile, options.Workspace, cancellationToken);
                if (result.Message is not null)
                {
                    error.WriteLine(result.Message);
                }

                output.WriteLine(JsonSerializer.Serialize(result, JsonSerializerOptions.Web));
                return result.Code;
            default:
                error.WriteLine("Invalid command or arguments. Use --help.");
                return ExitCode.InvalidInvocation;
        }
    }

    private static RunOptions? ReadRunOptions(string[] args)
    {
        if (args.Length % 2 != 0)
        {
            return null;
        }

        BenchmarkProfile? profile = null;
        string? workspace = null;
        for (var index = 2; index < args.Length; index += 2)
        {
            var value = args[index + 1];
            switch (args[index])
            {
                case "--profile" when profile is null && value is "smoke" or "standard":
                    profile = value == "standard" ? BenchmarkProfile.Standard : BenchmarkProfile.Smoke;
                    break;
                case "--workspace" when workspace is null && !string.IsNullOrWhiteSpace(value):
                    workspace = value;
                    break;
                default:
                    return null;
            }
        }

        return new RunOptions(profile ?? BenchmarkProfile.Standard, workspace);
    }

    private sealed record RunOptions(BenchmarkProfile Profile, string? Workspace);
}
