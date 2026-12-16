namespace DotNetPerformanceLab.Core.Catalog;

public sealed record BenchmarkScenario(
    string GuidePath,
    string DataRecipe,
    IReadOnlyList<BenchmarkGroup> Groups,
    Func<string> Demonstrate)
{
    private readonly Func<CancellationToken, ValueTask<string>>? _demonstrateAsync;

    public BenchmarkScenario(string guidePath, string dataRecipe, IReadOnlyList<BenchmarkGroup> groups,
        Func<CancellationToken, ValueTask<string>> demonstrateAsync)
        : this(guidePath, dataRecipe, groups,
            // Legacy callers may run under a single-threaded synchronization context.
            () => Task.Run(() => demonstrateAsync(CancellationToken.None).AsTask()).GetAwaiter().GetResult())
    {
        _demonstrateAsync = demonstrateAsync;
    }

    public bool CompareGcModes { get; init; }

    public CompilationComparison Compilation { get; init; }

    public BenchmarkMeasurement Measurement { get; init; }

    public bool UsesBoundedIoIterations { get; init; }

    public ValueTask<string> DemonstrateAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _demonstrateAsync is { } demonstrate
            ? demonstrate(cancellationToken)
            : ValueTask.FromResult(Demonstrate());
    }
}
