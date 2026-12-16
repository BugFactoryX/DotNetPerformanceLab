namespace DotNetPerformanceLab.Console.Presentation;

internal static class CatalogMenu
{
    private const string BackLabel = "Back to categories";
    private const string ExitLabel = "Exit";

    public static async Task RunAsync(IAnsiConsole terminal, BenchmarkCatalog catalog, CancellationToken cancellationToken)
    {
        var choices = catalog.GetCategorySummaries()
            .Select(category => new MenuChoice(category, FormattableString.Invariant(
                $"{category.Name} ({category.RegisteredBenchmarks} registered)")))
            .Append(new MenuChoice(null, ExitLabel))
            .ToArray();

        terminal.MarkupLine("[bold aqua]DotNetPerformanceLab[/]");
        while (true)
        {
            var choice = await terminal.PromptAsync(new SelectionPrompt<MenuChoice>()
                .Title("Benchmark categories")
                .UseConverter(item => Markup.Escape(item.Label))
                .AddChoices(choices), cancellationToken);

            if (choice.Category is not { } category)
            {
                return;
            }

            var benchmarks = catalog.GetByCategory(category.Id);
            terminal.WriteLine(category.Name);
            if (benchmarks.Count > 0)
            {
                await BrowseAsync(terminal, benchmarks, cancellationToken);
                continue;
            }

            terminal.WriteLine("No benchmarks registered.");
            var navigation = await terminal.PromptAsync(new SelectionPrompt<Navigation>()
                .Title("Return to the category list or exit")
                .UseConverter(action => action == Navigation.Back ? BackLabel : ExitLabel)
                .AddChoices(Navigation.Back, Navigation.Exit), cancellationToken);
            if (navigation == Navigation.Exit)
            {
                return;
            }
        }
    }

    private static async Task BrowseAsync(IAnsiConsole terminal, IReadOnlyList<BenchmarkDescriptor> benchmarks,
        CancellationToken cancellationToken)
    {
        var choices = benchmarks.Select(benchmark => new BenchmarkChoice(benchmark, $"{benchmark.Id}  {benchmark.Name}"))
            .Append(new BenchmarkChoice(null, BackLabel)).ToArray();
        while (true)
        {
            var choice = await terminal.PromptAsync(new SelectionPrompt<BenchmarkChoice>()
                .Title("Benchmarks")
                .UseConverter(item => Markup.Escape(item.Label))
                .AddChoices(choices), cancellationToken);
            if (choice.Benchmark is not { Scenario: { } scenario } benchmark)
            {
                return;
            }

            var action = await terminal.PromptAsync(new SelectionPrompt<string>()
                .Title(Markup.Escape(benchmark.Id))
                .AddChoices("Demonstration", "Documentation", "Run standard benchmark", "Run smoke", "Back"),
                cancellationToken);
            switch (action)
            {
                case "Demonstration":
                    try
                    {
                        terminal.WriteLine(await scenario.DemonstrateAsync(cancellationToken));
                    }
                    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                    {
                        terminal.WriteLine($"The demonstration could not access its files. {exception.Message}");
                    }

                    break;
                case "Documentation":
                    await ShowGuideAsync(terminal, benchmark, cancellationToken);
                    break;
                case "Run standard benchmark":
                case "Run smoke":
                    var profile = action == "Run smoke" ? BenchmarkProfile.Smoke : BenchmarkProfile.Standard;
                    terminal.WriteLine($"Starting {profile.ToString().ToLowerInvariant()} measurement. Press Ctrl+C to cancel.");
                    var result = await BenchmarkLauncher.RunAsync(benchmark, profile, null, cancellationToken);
                    BenchmarkRunView.Write(terminal, profile, result);
                    break;
            }
        }
    }

    private static async Task ShowGuideAsync(IAnsiConsole terminal, BenchmarkDescriptor benchmark, CancellationToken cancellationToken)
    {
        if (BenchmarkGuide.Locate(benchmark) is not { } path)
        {
            terminal.WriteLine("The packaged benchmark guide is unavailable.");
            return;
        }

        try
        {
            var guide = await File.ReadAllTextAsync(path, cancellationToken);
            terminal.WriteLine(path);
            terminal.Write(new Text(guide));
            terminal.WriteLine();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            terminal.WriteLine($"The packaged benchmark guide could not be read. {exception.Message}");
        }
    }

    private enum Navigation
    {
        Back,
        Exit
    }

    private sealed record MenuChoice(BenchmarkCategorySummary? Category, string Label);

    private sealed record BenchmarkChoice(BenchmarkDescriptor? Benchmark, string Label);
}
