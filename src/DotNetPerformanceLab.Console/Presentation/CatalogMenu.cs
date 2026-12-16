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
            if (benchmarks.Count == 0)
            {
                terminal.WriteLine("No benchmarks registered.");
            }

            if (benchmarks.Count > 0)
            {
                await BrowseAsync(terminal, benchmarks, cancellationToken);
                continue;
            }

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
                    terminal.WriteLine(await scenario.DemonstrateAsync(cancellationToken));
                    break;
                case "Documentation":
                    var path = BenchmarkGuide.Locate(benchmark);
                    terminal.WriteLine(path ?? "The packaged benchmark guide is unavailable.");
                    if (path is not null)
                    {
                        terminal.Write(new Text(await File.ReadAllTextAsync(path, cancellationToken)));
                        terminal.WriteLine();
                    }

                    break;
                case "Run standard benchmark":
                case "Run smoke":
                    var profile = action == "Run smoke" ? BenchmarkProfile.Smoke : BenchmarkProfile.Standard;
                    terminal.WriteLine($"Starting {profile.ToString().ToLowerInvariant()} measurement. Press Ctrl+C to cancel.");
                    var result = await BenchmarkLauncher.RunAsync(benchmark, profile, null, cancellationToken);
                    terminal.WriteLine(result.ArtifactDirectory ?? result.Message ?? result.Status);
                    if (result.Message is not null && result.ArtifactDirectory is not null)
                    {
                        terminal.WriteLine(result.Message);
                    }

                    break;
            }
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
