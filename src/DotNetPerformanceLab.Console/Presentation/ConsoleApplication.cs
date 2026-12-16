namespace DotNetPerformanceLab.Console.Presentation;

public static class ConsoleApplication
{
    private const string Help = """
        DotNetPerformanceLab Console

        Start without arguments to browse categories in an interactive ANSI terminal.
        Use --list to print categories or --help to display this help in any terminal.
        Use the DotNetPerformanceLab CLI for JSON output.
        """;

    public static AnsiConsoleSettings CreateTerminalSettings()
    {
        return new AnsiConsoleSettings
        {
            Enrichment = new ProfileEnrichment { UseDefaultEnrichers = false }
        };
    }

    public static async Task<ExitCode> RunAsync(string[] args, BenchmarkCatalog catalog, TextWriter output,
        TextWriter error, IAnsiConsole? terminal, CancellationToken cancellationToken = default)
    {
        switch (args)
        {
            case ["--help"]:
                output.WriteLine(Help);
                return ExitCode.Success;
            case ["--list"]:
                foreach (var category in catalog.GetCategorySummaries())
                {
                    output.WriteLine(FormattableString.Invariant($"{category.Name}  ({category.RegisteredBenchmarks} registered)"));
                }

                return ExitCode.Success;
            case []:
                if (terminal?.Profile.Capabilities is not { Interactive: true, Ansi: true })
                {
                    error.WriteLine("The menu needs an interactive ANSI terminal. Use --list or --help.");
                    return ExitCode.InvalidInvocation;
                }

                try
                {
                    await CatalogMenu.RunAsync(terminal, catalog, cancellationToken);
                    return ExitCode.Success;
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    return ExitCode.Cancelled;
                }
            default:
                error.WriteLine("Invalid arguments. Use --help.");
                return ExitCode.InvalidInvocation;
        }
    }
}
