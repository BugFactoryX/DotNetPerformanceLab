namespace DotNetPerformanceLab.CliTests;

public sealed class ConsoleMenuTests
{
    [Fact]
    public void RealTerminalSettingsPreserveCapabilitiesUnderGitHubActions()
    {
        using var output = new StringWriter();
        var settings = ConsoleApplication.CreateTerminalSettings();
        settings.Out = new AnsiConsoleOutput(output);
        settings.Ansi = AnsiSupport.Yes;
        settings.Interactive = InteractionSupport.Yes;
        settings.EnvironmentVariables = new Dictionary<string, string> { ["GITHUB_ACTIONS"] = "true" };

        var terminal = AnsiConsole.Create(settings);

        Assert.True(terminal.Profile.Capabilities.Ansi);
        Assert.True(terminal.Profile.Capabilities.Interactive);
    }

    [Theory]
    [InlineData(42)]
    [InlineData(120)]
    public async Task MenuOpensACategoryReturnsAndExitsWithScriptedKeys(int width)
    {
        using var terminal = new TestConsole();
        using var output = new StringWriter();
        using var error = new StringWriter();
        terminal.Profile.Capabilities.Interactive = true;
        terminal.Profile.Capabilities.Ansi = true;
        terminal.Profile.Width = width;
        terminal.Input.PushKey(ConsoleKey.Enter);
        terminal.Input.PushKey(ConsoleKey.Enter);
        for (var index = 0; index < BenchmarkCatalog.Default.Categories.Count; index++)
        {
            terminal.Input.PushKey(ConsoleKey.DownArrow);
        }

        terminal.Input.PushKey(ConsoleKey.Enter);

        var emptyCatalog = new BenchmarkCatalog(BenchmarkCatalog.Default.Categories, []);
        var exitCode = await ConsoleApplication.RunAsync([], emptyCatalog, output, error, terminal);

        Assert.Equal(ExitCode.Success, exitCode);
        Assert.Contains("Collections & Algorithms", terminal.Output);
        Assert.Contains("No benchmarks registered.", terminal.Output);
        Assert.Empty(error.ToString());
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task MissingTerminalCapabilityReturnsUsageWithoutPrompting(bool interactive, bool ansi)
    {
        using var terminal = new TestConsole();
        using var output = new StringWriter();
        using var error = new StringWriter();
        terminal.Profile.Capabilities.Interactive = interactive;
        terminal.Profile.Capabilities.Ansi = ansi;

        var exitCode = await ConsoleApplication.RunAsync([], BenchmarkCatalog.Default, output, error, terminal);

        Assert.Equal(ExitCode.InvalidInvocation, exitCode);
        Assert.Contains("--list", error.ToString());
        Assert.Empty(terminal.Output);
    }

    [Fact]
    public async Task MenuDemonstratesADescriptorSelectedByCategoryAndId()
    {
        using var terminal = new TestConsole();
        using var output = new StringWriter();
        using var error = new StringWriter();
        terminal.Profile.Capabilities.Interactive = true;
        terminal.Input.PushKey(ConsoleKey.Enter);
        terminal.Input.PushKey(ConsoleKey.Enter);
        terminal.Input.PushKey(ConsoleKey.Enter);
        Choose(terminal, BenchmarkCatalog.Default.GetByCategory("collections").Count);
        for (var index = 0; index < BenchmarkCatalog.Default.Categories.Count; index++)
        {
            terminal.Input.PushKey(ConsoleKey.DownArrow);
        }

        terminal.Input.PushKey(ConsoleKey.Enter);

        var exitCode = await ConsoleApplication.RunAsync([], BenchmarkCatalog.Default, output, error, terminal);

        Assert.Equal(ExitCode.Success, exitCode);
        Assert.Contains("collections.membership", terminal.Output);
        Assert.Contains("HashSet hits: 32", terminal.Output);
        Assert.Empty(error.ToString());
    }

    [Theory]
    [InlineData("collections.linq-loops", "Sequence iteration and LINQ", "Filter matches: LINQ 4")]
    [InlineData("collections.dictionary-lookup", "Dictionary, FrozenDictionary and ImmutableDictionary", "Frozen sum: 272")]
    [InlineData("collections.capacity", "Collection capacity and growth", "18 presized")]
    [InlineData("memory.array-pool", "Array allocation and pooled buffers", "Pooled checksum: 283")]
    [InlineData("memory.stack-buffer", "Heap arrays, spans and stack scratch buffers", "Stack span sum:")]
    [InlineData("memory.boxing", "Boxing and typed value processing", "Interface sum: 1544")]
    [InlineData("runtime.invocation", "Reflection, delegates and compiled expressions", "Compiled expression sum:")]
    [InlineData("gc.allocation-lifetime", "Allocation pressure and object lifetime", "Allocation checksums:")]
    [InlineData("gc.large-object-heap", "Large object heap and buffer reuse", "Buffer checksums:")]
    [InlineData("gc.collector-mode", "Workstation and Server garbage collection", "Active collector:")]
    [InlineData("concurrency.task-valuetask", "Task and ValueTask completion", "Scheduled ValueTask:")]
    [InlineData("concurrency.await-overhead", "Async and await wrapper overhead", "Pipeline sums:")]
    [InlineData("concurrency.task-scheduling", "Sequential and concurrent task scheduling", "Bounded sum:")]
    [InlineData("concurrency.parallel-loops", "Sequential and parallel loops", "Parallel CPU sum:")]
    [InlineData("concurrency.counter-contention", "Lock and Interlocked under contention", "Interlocked updates:")]
    [InlineData("concurrency.channels", "Bounded and unbounded channel pipelines", "Bounded consumed: 16")]
    [InlineData("runtime.jit-first-use", "First JIT use and warming", "First-use checksum:")]
    [InlineData("runtime.tiered-compilation", "Tiered compilation steady state", "Tiered workload checksum:")]
    [InlineData("runtime.dynamic-pgo", "Dynamic PGO and receiver shape", "Monomorphic checksum:")]
    [InlineData("runtime.simd", "Scalar and SIMD aggregation", "Scalar checksum:")]
    [InlineData("runtime.method-dispatch", "Method dispatch and inlining", "Direct checksum:")]
    [InlineData("runtime.deployment", "JIT, ReadyToRun and Native AOT deployment", "Deployment checksum:")]
    [InlineData("serialization.json-libraries", "System.Text.Json and Newtonsoft.Json", "JSON round trip:")]
    [InlineData("serialization.source-generation", "Reflection and source-generated JSON", "Generated round trip:")]
    [InlineData("serialization.json-first-use", "First use of JSON serializers", "Generated round trip:")]
    [InlineData("serialization.streaming", "Buffered and streaming JSON aggregation", "Rows processed:")]
    [InlineData("serialization.utf8", "UTF-16 strings and UTF-8 buffers", "UTF-8 bytes:")]
    [InlineData("serialization.file-io", "Sequential file and stream I/O", "File bytes verified:")]
    [InlineData("serialization.json-binary", "JSON and Protocol Buffers", "Shared snapshot rows:")]
    public async Task MenuShowsTheAdvancedGuideAndDemo(string id, string title, string demoText)
    {
        using var terminal = new TestConsole();
        using var output = new StringWriter();
        using var error = new StringWriter();
        terminal.Profile.Capabilities.Interactive = true;
        terminal.Profile.Width = 120;
        var catalog = BenchmarkCatalog.Default;
        var descriptor = Assert.IsType<BenchmarkDescriptor>(catalog.Find(id));
        var categories = catalog.Categories.ToArray();
        var benchmarks = catalog.GetByCategory(descriptor.CategoryId).ToArray();
        var category = Array.FindIndex(categories, item => item.Id == descriptor.CategoryId);
        var benchmark = Array.IndexOf(benchmarks, descriptor);
        Assert.InRange(category, 0, categories.Length - 1);
        Assert.InRange(benchmark, 0, benchmarks.Length - 1);

        Choose(terminal, category);
        Choose(terminal, benchmark);
        Choose(terminal, 1);
        Choose(terminal, benchmark);
        Choose(terminal, 0);
        Choose(terminal, benchmarks.Length);
        Choose(terminal, categories.Length);

        var exitCode = await ConsoleApplication.RunAsync([], catalog, output, error, terminal);

        Assert.Equal(ExitCode.Success, exitCode);
        Assert.Contains(title, terminal.Output, StringComparison.Ordinal);
        Assert.Contains("Actual measured results", terminal.Output, StringComparison.Ordinal);
        Assert.Contains(demoText, terminal.Output, StringComparison.Ordinal);
        Assert.Empty(error.ToString());
    }

    [Fact]
    public async Task MenuRemainsUsableWhenAFileBasedDemonstrationFails()
    {
        using var terminal = new TestConsole();
        using var output = new StringWriter();
        using var error = new StringWriter();
        var category = new BenchmarkCategory("example", "Example");
        var failing = new BenchmarkDescriptor("example.file", "File example", category.Id)
        {
            Scenario = new BenchmarkScenario("Docs/benchmarks/example/file/README.md", "fixture", [],
                () => throw new IOException("Fixture unavailable."))
        };
        var catalog = new BenchmarkCatalog([category], [failing]);

        terminal.Profile.Capabilities.Interactive = true;
        Choose(terminal, 0);
        Choose(terminal, 0);
        Choose(terminal, 0);
        Choose(terminal, 1);
        Choose(terminal, 1);

        var exitCode = await ConsoleApplication.RunAsync([], catalog, output, error, terminal);

        Assert.Equal(ExitCode.Success, exitCode);
        Assert.Contains("Fixture unavailable.", terminal.Output);
        Assert.Empty(error.ToString());
    }

    private static void Choose(TestConsole terminal, int position)
    {
        for (var index = 0; index < position; index++)
        {
            terminal.Input.PushKey(ConsoleKey.DownArrow);
        }

        terminal.Input.PushKey(ConsoleKey.Enter);
    }
}
