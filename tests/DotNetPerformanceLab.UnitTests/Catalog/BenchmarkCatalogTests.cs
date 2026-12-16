namespace DotNetPerformanceLab.UnitTests.Catalog;

public sealed class BenchmarkCatalogTests
{
    [Fact]
    public void CatalogListsEveryRegisteredBenchmarkInOrder()
    {
        var catalog = BenchmarkCatalog.Default;

        var summaries = catalog.GetCategorySummaries();

        Assert.Equal(10, summaries.Count);
        Assert.Equal(32, summaries.Sum(category => category.RegisteredBenchmarks));
        Assert.Equal(new[]
        {
            "collections.membership", "memory.segment-parse", "text.compose",
            "collections.linq-loops", "collections.dictionary-lookup", "collections.capacity",
            "memory.array-pool", "memory.stack-buffer", "memory.boxing", "runtime.invocation",
            "gc.allocation-lifetime", "gc.large-object-heap", "gc.collector-mode",
            "concurrency.task-valuetask", "concurrency.await-overhead", "concurrency.task-scheduling",
            "concurrency.parallel-loops", "concurrency.counter-contention", "concurrency.channels",
            "runtime.jit-first-use", "runtime.tiered-compilation", "runtime.dynamic-pgo",
            "runtime.simd", "runtime.method-dispatch", "runtime.deployment",
            "serialization.json-libraries", "serialization.source-generation", "serialization.json-first-use",
            "serialization.streaming", "serialization.utf8", "serialization.file-io", "serialization.json-binary"
        },
            catalog.Benchmarks.Select(benchmark => benchmark.Id));
    }

    [Theory]
    [InlineData("collections.membership", 3)]
    [InlineData("memory.segment-parse", 1)]
    [InlineData("text.compose", 2)]
    [InlineData("collections.linq-loops", 3)]
    [InlineData("collections.dictionary-lookup", 3)]
    [InlineData("collections.capacity", 2)]
    [InlineData("memory.array-pool", 2)]
    [InlineData("memory.stack-buffer", 1)]
    [InlineData("memory.boxing", 1)]
    [InlineData("runtime.invocation", 3)]
    [InlineData("gc.allocation-lifetime", 1)]
    [InlineData("gc.large-object-heap", 1)]
    [InlineData("gc.collector-mode", 1)]
    [InlineData("concurrency.task-valuetask", 2)]
    [InlineData("concurrency.await-overhead", 2)]
    [InlineData("concurrency.task-scheduling", 2)]
    [InlineData("concurrency.parallel-loops", 2)]
    [InlineData("concurrency.counter-contention", 1)]
    [InlineData("concurrency.channels", 1)]
    [InlineData("runtime.jit-first-use", 3)]
    [InlineData("runtime.tiered-compilation", 1)]
    [InlineData("runtime.dynamic-pgo", 1)]
    [InlineData("runtime.simd", 1)]
    [InlineData("runtime.method-dispatch", 2)]
    [InlineData("runtime.deployment", 3)]
    [InlineData("serialization.json-libraries", 2)]
    [InlineData("serialization.source-generation", 2)]
    [InlineData("serialization.json-first-use", 2)]
    [InlineData("serialization.streaming", 1)]
    [InlineData("serialization.utf8", 2)]
    [InlineData("serialization.file-io", 2)]
    [InlineData("serialization.json-binary", 2)]
    public async Task RegisteredScenariosHaveDistinctGroupsGuidesAndDemonstrations(string id, int groups)
    {
        var catalog = BenchmarkCatalog.Default;

        var scenario = Assert.IsType<BenchmarkScenario>(catalog.Find(id)?.Scenario);

        Assert.Equal(groups, scenario.Groups.Count);
        Assert.Equal(groups, scenario.Groups.Select(group => group.Name).Distinct().Count());
        if (scenario.Measurement == BenchmarkMeasurement.Microbenchmark)
        {
            Assert.Equal(groups, scenario.Groups.Select(group => group.TypeName).Distinct().Count());
        }
        Assert.EndsWith("/README.md", scenario.GuidePath);
        Assert.NotEmpty(await scenario.DemonstrateAsync(CancellationToken.None));
        Assert.NotEmpty(scenario.Demonstrate());
        Assert.Null(catalog.Find("unregistered"));
    }

    [Fact]
    public void GuideLookupStaysWithinThePackagedBenchmarkDirectory()
    {
        var existing = typeof(BenchmarkCatalogTests).Assembly.Location;
        var relative = Path.GetRelativePath(AppContext.BaseDirectory, existing);
        foreach (var path in new[] { existing, relative, $"Docs/benchmarks/../../{relative}", "invalid\0.md", "" })
        {
            var descriptor = new BenchmarkDescriptor("collections.fixture", "Fixture", "collections")
            {
                Scenario = new BenchmarkScenario(path, "fixture", [], () => "demo")
            };

            Assert.Null(BenchmarkGuide.Locate(descriptor));
        }
    }

    [Fact]
    public void CategoriesOnlyCountTheirRegisteredBenchmarks()
    {
        var collections = new BenchmarkCategory("collections", "Collections");
        var memory = new BenchmarkCategory("memory", "Memory");
        var descriptor = new BenchmarkDescriptor("collections.fixture", "Catalog fixture", collections.Id);
        var input = new List<BenchmarkDescriptor> { descriptor };
        var catalog = new BenchmarkCatalog([collections, memory], input);
        input.Clear();

        var summaries = catalog.GetCategorySummaries();

        Assert.Collection(summaries,
            category => Assert.Equal(new BenchmarkCategorySummary(collections.Id, collections.Name, 1), category),
            category => Assert.Equal(new BenchmarkCategorySummary(memory.Id, memory.Name, 0), category));
        Assert.Equal(descriptor, Assert.Single(catalog.GetByCategory(collections.Id)));
        Assert.Empty(catalog.GetByCategory(memory.Id));
    }

    [Fact]
    public void DuplicateCategoryIdsAreRejected()
    {
        var category = new BenchmarkCategory("collections", "Collections");

        var exception = Assert.Throws<ArgumentException>(() => new BenchmarkCatalog([category, category], []));

        Assert.Equal("categories", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Collections")]
    [InlineData("has space")]
    [InlineData("ends-with-")]
    public void InvalidCategoryIdsAreRejected(string id)
    {
        var category = new BenchmarkCategory(id, "Collections");

        var exception = Assert.Throws<ArgumentException>(() => new BenchmarkCatalog([category], []));

        Assert.Equal("categories", exception.ParamName);
    }

    [Fact]
    public void DuplicateBenchmarkIdsAreRejected()
    {
        var category = new BenchmarkCategory("collections", "Collections");
        var descriptor = new BenchmarkDescriptor("collections.fixture", "Catalog fixture", category.Id);

        var exception = Assert.Throws<ArgumentException>(() => new BenchmarkCatalog([category], [descriptor, descriptor]));

        Assert.Equal("benchmarks", exception.ParamName);
    }

    [Theory]
    [InlineData("collections.fixture", "unknown", "Fixture")]
    [InlineData("wrong.fixture", "collections", "Fixture")]
    [InlineData("collections.fixture.extra", "collections", "Fixture")]
    [InlineData("collections.Fixture", "collections", "Fixture")]
    [InlineData("collections.fixture", "collections", " ")]
    public void InvalidBenchmarkRegistrationsAreRejected(string id, string categoryId, string name)
    {
        var category = new BenchmarkCategory("collections", "Collections");
        var descriptor = new BenchmarkDescriptor(id, name, categoryId);

        var exception = Assert.Throws<ArgumentException>(() => new BenchmarkCatalog([category], [descriptor]));

        Assert.Equal("benchmarks", exception.ParamName);
    }
}
