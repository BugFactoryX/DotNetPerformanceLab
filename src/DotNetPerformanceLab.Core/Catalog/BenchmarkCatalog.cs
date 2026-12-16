namespace DotNetPerformanceLab.Core.Catalog;

public sealed class BenchmarkCatalog
{
    private static readonly Regex SlugPattern = new(@"\A[a-z][a-z0-9]*(?:-[a-z0-9]+)*\z", RegexOptions.NonBacktracking);

    public BenchmarkCatalog(IEnumerable<BenchmarkCategory> categories, IEnumerable<BenchmarkDescriptor> benchmarks)
    {
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(benchmarks);

        var categoryList = new List<BenchmarkCategory>();
        foreach (var category in categories)
        {
            ArgumentNullException.ThrowIfNull(category);
            if (string.IsNullOrWhiteSpace(category.Id) || !SlugPattern.IsMatch(category.Id) ||
                string.IsNullOrWhiteSpace(category.Name) || categoryList.Exists(existing => existing.Id == category.Id))
            {
                throw new ArgumentException("Categories need a unique lowercase slug and a display name.", nameof(categories));
            }

            categoryList.Add(category);
        }

        var benchmarkList = new List<BenchmarkDescriptor>();
        foreach (var benchmark in benchmarks)
        {
            ArgumentNullException.ThrowIfNull(benchmark);
            var categoryPrefix = benchmark.CategoryId + ".";
            if (!categoryList.Exists(category => category.Id == benchmark.CategoryId) ||
                string.IsNullOrWhiteSpace(benchmark.Id) ||
                !benchmark.Id.StartsWith(categoryPrefix, StringComparison.Ordinal) ||
                !SlugPattern.IsMatch(benchmark.Id.AsSpan(categoryPrefix.Length)) ||
                string.IsNullOrWhiteSpace(benchmark.Name) ||
                benchmarkList.Exists(existing => existing.Id == benchmark.Id))
            {
                throw new ArgumentException("Benchmarks need a unique category.scenario ID, a known category and a display name.", nameof(benchmarks));
            }

            benchmarkList.Add(benchmark);
        }

        Categories = categoryList.AsReadOnly();
        Benchmarks = benchmarkList.AsReadOnly();
    }

    public static BenchmarkCatalog Default { get; } = new(
        [
            new("collections", "Collections & Algorithms"),
            new("memory", "Memory & Allocation"),
            new("text", "Strings & Text Processing"),
            new("gc", "Garbage Collection"),
            new("concurrency", "Async & Concurrency"),
            new("runtime", "Runtime & Compilation"),
            new("serialization", "Serialization & Data Processing"),
            new("database", "Database & EF Core"),
            new("http", "ASP.NET Core Performance"),
            new("diagnostics", "Diagnostics & Observability")
        ],
        [
            new("collections.membership", "List versus HashSet membership", "collections")
            {
                Scenario = new(
                    "Docs/benchmarks/collections/membership/README.md",
                    "ordinal-keys-v1: key-{index:D8}; batch positions permuted by 17 modulo 64",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Collections.SingleLookupBenchmarks", "Single lookup", "lookup", 12, 2),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Collections.BatchLookupBenchmarks", "Repeated lookup", "lookup in a batch of 64", 18, 2),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Collections.CollectionBuildBenchmarks", "Collection construction", "collection built", 6, 2)
                    ],
                    DemonstrateMembership)
            },
            new("memory.segment-parse", "Delimited integer parsing", "memory")
            {
                Scenario = new(
                    "Docs/benchmarks/memory/segment-parse/README.md",
                    "decimal-tokens-v1: (142857 + index * 104729) modulo 1000000000",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Memory.SegmentParseBenchmarks", "Delimited integer parsing", "input parsed", 9, 3)
                    ],
                    DemonstrateParsing)
            },
            new("text.compose", "String construction", "text")
            {
                Scenario = new(
                    "Docs/benchmarks/text/compose/README.md",
                    "padded-fragments-v1: P{index:D3} padded with periods",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Text.FixedConstructionBenchmarks", "Four fragments", "string built", 8, 4),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Text.BatchConstructionBenchmarks", "Repeated construction", "string built", 12, 4)
                    ],
                    DemonstrateConstruction)
            },
            new("collections.linq-loops", "Sequence iteration and LINQ", "collections")
            {
                Scenario = new(
                    "Docs/benchmarks/collections/linq-loops/README.md",
                    "sequence-v1: (index * 17 + 3) & 4095; keep multiples of four; project unchecked 3 * value + 1",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Collections.SequenceFilteringBenchmarks", "Filter to array", "array materialized", 6, 3),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Collections.SequenceProjectionBenchmarks", "Project to array", "array materialized", 6, 3),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Collections.SequenceAggregationBenchmarks", "Sum", "sequence summed", 6, 3)
                    ],
                    DemonstrateSequence)
            },
            new("collections.dictionary-lookup", "Dictionary, FrozenDictionary and ImmutableDictionary", "collections")
            {
                Scenario = new(
                    "Docs/benchmarks/collections/dictionary-lookup/README.md",
                    "ordinal-map-v1: key-{index:D8} -> index + 1; midpoint hit, matching-prefix miss or 64 permuted probes with 50% hits",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Collections.DictionaryConstructionBenchmarks", "Dictionary construction", "dictionary built", 6, 3),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Collections.DictionaryLookupBenchmarks", "Dictionary lookup", "lookup", 12, 3),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Collections.DictionaryBatchLookupBenchmarks", "Dictionary batch", "lookup in a batch of 64", 6, 3)
                    ],
                    DemonstrateDictionaries)
            },
            new("collections.capacity", "Collection capacity and growth", "collections")
            {
                Scenario = new(
                    "Docs/benchmarks/collections/capacity/README.md",
                    "capacity-v1: input (index * 17 + 3) & 4095; dictionary keys are indices",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Collections.ListCapacityBenchmarks", "List capacity", "list built", 4, 2),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Collections.DictionaryCapacityBenchmarks", "Dictionary capacity", "dictionary built", 4, 2)
                    ],
                    DemonstrateCapacity)
            },
            new("memory.array-pool", "Array allocation and pooled buffers", "memory")
            {
                Scenario = new(
                    "Docs/benchmarks/memory/array-pool/README.md",
                    "byte-buffer-v1: fill requested slice with marker 13 + pass; sample first and last byte; clear leases on return",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Memory.BufferLifecycleBenchmarks", "Buffer lifecycle", "buffer batch", 8, 2),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Memory.BufferReuseBenchmarks", "Buffer reuse", "buffer pass in a batch of eight", 4, 2)
                    ],
                    DemonstratePool)
            },
            new("memory.stack-buffer", "Heap arrays, spans and stack scratch buffers", "memory")
            {
                Scenario = new(
                    "Docs/benchmarks/memory/stack-buffer/README.md",
                    "scratch-buffer-v1: write (index * 3) xor length and sum; stack length capped at 256 integers",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Memory.ScratchBufferBenchmarks", "Scratch storage", "scratch buffer processed", 6, 3)
                    ],
                    DemonstrateScratchBuffer)
            },
            new("memory.boxing", "Boxing and typed value processing", "memory")
            {
                Scenario = new(
                    "Docs/benchmarks/memory/boxing/README.md",
                    "numeric-samples-v1: readonly structs with value 17 * index - 31; sum into Int64",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Memory.BoxingBenchmarks", "Boxing paths", "batch summed", 8, 4)
                    ],
                    DemonstrateBoxing)
            },
            new("runtime.invocation", "Reflection, delegates and compiled expressions", "runtime")
            {
                Scenario = new(
                    "Docs/benchmarks/runtime/invocation/README.md",
                    "invocation-v1: discover or bind Mix/Offset; invoke Mix with (index * 17 + 3) & 4095 and sum into Int64",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Runtime.MethodDiscoveryBenchmarks", "Method discovery", "method resolved", 4, 2),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Runtime.DelegateCreationBenchmarks", "Delegate creation", "delegate created", 4, 2),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Runtime.InvocationBatchBenchmarks", "Invocation batch", "batch invoked", 10, 5)
                    ],
                    DemonstrateInvocation)
            },
            new("gc.allocation-lifetime", "Allocation pressure and object lifetime", "gc")
            {
                Scenario = new(
                    "Docs/benchmarks/gc/allocation-lifetime/README.md",
                    "allocation-cells-v1: one or 64 root slots, 64 or 4096 updates, reused cells allocated in setup",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.GarbageCollection.AllocationLifetimeBenchmarks", "Allocation lifetime", "allocation batch", 6, 3)
                    ],
                    DemonstrateAllocationLifetime)
            },
            new("gc.large-object-heap", "Large object heap and buffer reuse", "gc")
            {
                Scenario = new(
                    "Docs/benchmarks/gc/large-object-heap/README.md",
                    "loh-buffers-v1: eight full-buffer fills per invocation, 4096 to 131072 bytes, sample first and last byte",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.GarbageCollection.LargeObjectHeapBenchmarks", "Large object buffers", "buffer processed", 8, 2)
                    ],
                    DemonstrateLargeObjectHeap)
            },
            new("gc.collector-mode", "Workstation and Server garbage collection", "gc")
            {
                Scenario = new(
                    "Docs/benchmarks/gc/collector-mode/README.md",
                    "gc-mode-v1: identical allocation and 64 roots per process, 64 or 4096 objects per batch",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.GarbageCollection.GcModeBenchmarks", "Collector mode", "allocation batch", 4, 2)
                    ],
                    DemonstrateCollectorMode) { CompareGcModes = true }
            },
            new("concurrency.task-valuetask", "Task and ValueTask completion", "concurrency")
            {
                Scenario = new(
                    "Docs/benchmarks/concurrency/task-valuetask/README.md",
                    "completion-v1: deterministic transform with 16 rounds, input 16 or 256, one scheduler yield on the suspended path",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Concurrency.CompletedTaskBenchmarks", "Synchronous completion", "operation completed", 4, 2),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Concurrency.SuspendedTaskBenchmarks", "Asynchronous completion", "operation completed", 4, 2)
                    ],
                    DemonstrateTaskCompletion)
            },
            new("concurrency.await-overhead", "Async and await wrapper overhead", "concurrency")
            {
                Scenario = new(
                    "Docs/benchmarks/concurrency/await-overhead/README.md",
                    "await-wrapper-v1: equal synchronous completion or a pipeline with one or four scheduler yields",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Concurrency.CompletedWrapperBenchmarks", "Completed wrapper", "operation completed", 6, 3),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Concurrency.PipelineWrapperBenchmarks", "Pipeline wrapper", "pipeline completed", 4, 2)
                    ],
                    DemonstrateAwaitOverhead)
            },
            new("concurrency.task-scheduling", "Sequential and concurrent task scheduling", "concurrency")
            {
                Scenario = new(
                    "Docs/benchmarks/concurrency/task-scheduling/README.md",
                    "task-scheduling-v1: 16 or 64 inputs, one yield for simulated I/O or scheduled CPU work, degree four for bounded runs",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Concurrency.SimulatedIoBatchBenchmarks", "Simulated I/O task batch", "batch processed", 6, 3),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Concurrency.CpuTaskBatchBenchmarks", "CPU task batch", "batch processed", 6, 3)
                    ],
                    DemonstrateTaskScheduling)
            },
            new("concurrency.parallel-loops", "Sequential and parallel loops", "concurrency")
            {
                Scenario = new(
                    "Docs/benchmarks/concurrency/parallel-loops/README.md",
                    "parallel-loops-v1: deterministic input, 256 CPU rounds or one scheduler yield per item, degree two or four",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Concurrency.ParallelCpuBenchmarks", "CPU loop", "batch processed", 8, 2),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Concurrency.ParallelAsyncBenchmarks", "Asynchronous loop", "batch processed", 8, 2)
                    ],
                    DemonstrateParallelLoops)
            },
            new("concurrency.counter-contention", "Lock and Interlocked under contention", "concurrency")
            {
                Scenario = new(
                    "Docs/benchmarks/concurrency/counter-contention/README.md",
                    "contention-v1: four workers perform 128 or 4096 increments each on shared or private counters",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Concurrency.CounterBenchmarks", "Counter updates", "counter batch", 8, 2)
                    ],
                    DemonstrateCounterContention)
            },
            new("concurrency.channels", "Bounded and unbounded channel pipelines", "concurrency")
            {
                Scenario = new(
                    "Docs/benchmarks/concurrency/channels/README.md",
                    "channels-v1: two producers and two consumers process 16 or 256 inputs, bounded capacity eight, no drops",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Concurrency.ChannelBenchmarks", "Channel pipeline", "batch consumed", 4, 2)
                    ],
                    DemonstrateChannels)
            },
            new("runtime.jit-first-use", "First JIT use and warming", "runtime")
            {
                Scenario = new(
                    "Docs/benchmarks/runtime/jit-first-use/README.md",
                    "runtime-checksum-v1, fresh processes, sizes 16 and 256, ReadyToRun and PGO off",
                    [
                        new("DotNetPerformanceLab.RuntimeProbe.ProbeRun", "First invocation", "batch completed", 4, 2),
                        new("DotNetPerformanceLab.RuntimeProbe.ProbeRun", "Active warm-up", "warm-up window", 4, 2),
                        new("DotNetPerformanceLab.RuntimeProbe.ProbeRun", "Post-warm-up kernel", "batch completed", 4, 2)
                    ],
                    DemonstrateFirstJitUse) { Measurement = BenchmarkMeasurement.FirstUse }
            },
            new("runtime.tiered-compilation", "Tiered compilation steady state", "runtime")
            {
                Scenario = new(
                    "Docs/benchmarks/runtime/tiered-compilation/README.md",
                    "runtime-checksum-v1, sizes 16 and 256, compare isolated tiered jobs with PGO and ReadyToRun off",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Runtime.TieredCompilationBenchmarks", "Tiered kernel", "batch completed", 4, 2)
                    ],
                    DemonstrateTieredCompilation) { Compilation = CompilationComparison.TieredCompilation }
            },
            new("runtime.dynamic-pgo", "Dynamic PGO and receiver shape", "runtime")
            {
                Scenario = new(
                    "Docs/benchmarks/runtime/dynamic-pgo/README.md",
                    "runtime-dispatch-v1, equivalent targets, one or two sealed receiver types, sizes 16 and 256",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Runtime.DynamicPgoBenchmarks", "Profiled interface call site", "batch completed", 8, 4)
                    ],
                    DemonstrateDynamicPgo) { Compilation = CompilationComparison.DynamicPgo }
            },
            new("runtime.simd", "Scalar and SIMD aggregation", "runtime")
            {
                Scenario = new(
                    "Docs/benchmarks/runtime/simd/README.md",
                    "vector-sum-v1, exact Int64 reduction, signed inputs, sizes 16, 1031 and 32771",
                    [CreateVectorAggregationGroup()],
                    DemonstrateSimd)
            },
            new("runtime.method-dispatch", "Method dispatch and inlining", "runtime")
            {
                Scenario = new(
                    "Docs/benchmarks/runtime/method-dispatch/README.md",
                    "runtime-dispatch-v1, deterministic transform, exact receiver and constrained generic comparisons, sizes 16 and 256",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Runtime.MethodDispatchBenchmarks", "Dispatch paths", "batch completed", 10, 5),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Runtime.InliningBenchmarks", "Inlining hints", "batch completed", 4, 2)
                    ],
                    DemonstrateMethodDispatch) { Compilation = CompilationComparison.MethodDispatch }
            },
            new("runtime.deployment", "JIT, ReadyToRun and Native AOT deployment", "runtime")
            {
                Scenario = new(
                    "Docs/benchmarks/runtime/deployment/README.md",
                    "runtime-checksum-v1, same 256-value kernel, separately published executables and fresh child processes",
                    [
                        new("DotNetPerformanceLab.RuntimeProbe.ProbeRun", "First process launch", "process readiness", 4, 1) { MinimumVariants = 1 },
                        new("DotNetPerformanceLab.RuntimeProbe.ProbeRun", "Repeated process launch", "process readiness", 4, 1) { MinimumVariants = 1 },
                        new("DotNetPerformanceLab.RuntimeProbe.ProbeRun", "Published steady state", "batch completed", 4, 1) { MinimumVariants = 1 }
                    ],
                    DemonstrateDeployment) { Measurement = BenchmarkMeasurement.Deployment }
            },
            new("serialization.json-libraries", "System.Text.Json and Newtonsoft.Json", "serialization")
            {
                Scenario = new(
                    "Docs/benchmarks/serialization/json-libraries/README.md",
                    "json-library-v1, canonical camelCase JSON and included nulls, DTO or nested graph with 64 or 8192 rows",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Serialization.JsonLibraryWriteBenchmarks", "JSON serialization", "document written", 6, 2),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Serialization.JsonLibraryReadBenchmarks", "JSON deserialization", "document read", 6, 2)
                    ],
                    DemonstrateJsonLibraries)
            },
            new("serialization.source-generation", "Reflection and source-generated JSON", "serialization")
            {
                Scenario = new(
                    "Docs/benchmarks/serialization/source-generation/README.md",
                    "json-snapshot-v1, deterministic 16- or 512-row graph, matched metadata and JSON contract",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Serialization.GeneratedJsonWriteBenchmarks", "JSON metadata serialization", "document written", 4, 2),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Serialization.GeneratedJsonReadBenchmarks", "JSON metadata deserialization", "document read", 4, 2)
                    ],
                    DemonstrateSourceGeneration)
            },
            new("serialization.json-first-use", "First use of JSON serializers", "serialization")
            {
                Scenario = new(
                    "Docs/benchmarks/serialization/json-first-use/README.md",
                    "json-snapshot-v1, 16 or 512 rows, fresh process per operation and serializer configuration",
                    [
                        new("DotNetPerformanceLab.JsonProbe.JsonProbeRun", "First JSON serialization", "first document written", 4, 2),
                        new("DotNetPerformanceLab.JsonProbe.JsonProbeRun", "First JSON deserialization", "first document read", 4, 2)
                    ],
                    DemonstrateSourceGeneration) { Measurement = BenchmarkMeasurement.JsonFirstUse }
            },
            new("serialization.streaming", "Buffered and streaming JSON aggregation", "serialization")
            {
                Scenario = new(
                    "Docs/benchmarks/serialization/streaming/README.md",
                    "json-rows-v1, aggregate identical UTF-8 arrays of 16 or 8192 rows with memory-backed input",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Serialization.JsonStreamingBenchmarks", "JSON array aggregation", "array aggregated", 10, 5)
                    ],
                    DemonstrateStreaming)
            },
            new("serialization.utf8", "UTF-16 strings and UTF-8 buffers", "serialization")
            {
                Scenario = new(
                    "Docs/benchmarks/serialization/utf8/README.md",
                    "json-rows-v1, 256 ASCII or Unicode rows, identical decoded values and output byte ownership",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Serialization.Utf8JsonReadBenchmarks", "UTF-8 input paths", "array aggregated", 8, 4),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Serialization.Utf8JsonWriteBenchmarks", "UTF-8 output paths", "array written", 6, 3)
                    ],
                    DemonstrateUtf8)
            },
            new("serialization.file-io", "Sequential file and stream I/O", "serialization")
            {
                Scenario = new(
                    "Docs/benchmarks/serialization/file-io/README.md",
                    "ascii-file-v1, 4096 or 1048576 bytes, 4096 or 65536 buffers, cached filesystem, bounded writes",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Serialization.FileReadBenchmarks", "Sequential file reading", "file read and summed", 24, 6),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Serialization.FileWriteBenchmarks", "Sequential file writing", "file written", 16, 4)
                    ],
                    DemonstrateFileIo) { UsesBoundedIoIterations = true }
            },
            new("serialization.json-binary", "JSON and Protocol Buffers", "serialization")
            {
                Scenario = new(
                    "Docs/benchmarks/serialization/json-binary/README.md",
                    "json-snapshot-v1, 16 or 512 rows, same CLR schema with stable numeric protobuf tags",
                    [
                        new("DotNetPerformanceLab.Benchmarks.Micro.Serialization.BinaryWriteBenchmarks", "Format serialization", "document written", 4, 2),
                        new("DotNetPerformanceLab.Benchmarks.Micro.Serialization.BinaryReadBenchmarks", "Format deserialization", "document read", 4, 2)
                    ],
                    DemonstrateBinarySchema)
            }
        ]);

    public IReadOnlyList<BenchmarkCategory> Categories { get; }

    public IReadOnlyList<BenchmarkDescriptor> Benchmarks { get; }

    public BenchmarkDescriptor? Find(string id)
    {
        return Benchmarks.FirstOrDefault(benchmark => benchmark.Id == id);
    }

    public IReadOnlyList<BenchmarkCategorySummary> GetCategorySummaries()
    {
        return Categories.Select(category => new BenchmarkCategorySummary(
            category.Id, category.Name, Benchmarks.Count(benchmark => benchmark.CategoryId == category.Id))).ToArray();
    }

    public IReadOnlyList<BenchmarkDescriptor> GetByCategory(string categoryId)
    {
        return Benchmarks.Where(benchmark => benchmark.CategoryId == categoryId).ToArray();
    }

    private static BenchmarkGroup CreateVectorAggregationGroup()
    {
        var variants = 1 + (VectorAggregationWorkload.SupportsVector ? 1 : 0) +
            (VectorAggregationWorkload.SupportsVector128 ? 1 : 0) + (VectorAggregationWorkload.SupportsVector256 ? 1 : 0);
        return new BenchmarkGroup("DotNetPerformanceLab.Benchmarks.Micro.Runtime.VectorAggregationBenchmarks",
            "Vector sum", "array summed", 3 * variants, variants)
        {
            MinimumVariants = 1
        };
    }

    private static string DemonstrateMembership()
    {
        var keys = MembershipWorkload.CreateKeys(16);
        var list = MembershipWorkload.BuildList(keys);
        var set = MembershipWorkload.BuildHashSet(keys);
        var probes = MembershipWorkload.CreateProbes(keys, 50);
        return FormattableString.Invariant(
            $"List hits: {MembershipWorkload.CountListHits(list, probes)}. HashSet hits: {MembershipWorkload.CountHashSetHits(set, probes)}.");
    }

    private static string DemonstrateParsing()
    {
        const string input = "17,23,42";
        var split = SegmentParser.ParseSplit(input);
        var substring = SegmentParser.ParseSubstring(input);
        var span = SegmentParser.ParseSpan(input);
        return FormattableString.Invariant($"Parsed {input}. Sums: split {split.Sum}, substring {substring.Sum}, span {span.Sum}.");
    }

    private static string DemonstrateConstruction()
    {
        string[] fragments = ["net", "10", "-", "lab"];
        return $"Concatenation: {StringConstruction.Concatenate(fragments)}. Builder: {StringConstruction.Build(fragments)}. Concat: {StringConstruction.Concat(fragments)}.";
    }

    private static string DemonstrateSequence()
    {
        var input = SequenceWorkload.CreateInput(16);
        return FormattableString.Invariant(
            $"Filter matches: LINQ {SequenceWorkload.FilterWithLinq(input).Length}, for {SequenceWorkload.FilterWithFor(input).Length}, foreach {SequenceWorkload.FilterWithForeach(input).Length}. First projected value: {SequenceWorkload.ProjectWithLinq(input)[0]}. Sum: {SequenceWorkload.SumWithLinq(input)}.");
    }

    private static string DemonstrateDictionaries()
    {
        var keys = MembershipWorkload.CreateKeys(16);
        var entries = DictionaryLookupWorkload.CreateEntries(keys);
        var probes = MembershipWorkload.CreateProbes(keys, hitPercent: 50);
        var dictionary = DictionaryLookupWorkload.BuildDictionary(entries);
        var frozen = DictionaryLookupWorkload.BuildFrozen(entries);
        var immutable = DictionaryLookupWorkload.BuildImmutable(entries);
        return FormattableString.Invariant(
            $"Dictionary sum: {DictionaryLookupWorkload.SumMatches(dictionary, probes)}. Frozen sum: {DictionaryLookupWorkload.SumMatches(frozen, probes)}. Immutable sum: {DictionaryLookupWorkload.SumMatches(immutable, probes)}.");
    }

    private static string DemonstrateCapacity()
    {
        var input = SequenceWorkload.CreateInput(18);
        var list = CapacityWorkload.BuildList(input, presize: false);
        var presizedList = CapacityWorkload.BuildList(input, presize: true);
        var dictionary = CapacityWorkload.BuildDictionary(input, presize: false);
        var presizedDictionary = CapacityWorkload.BuildDictionary(input, presize: true);
        return FormattableString.Invariant(
            $"List capacity: {list.Capacity} default, {presizedList.Capacity} presized. Dictionary capacity: {dictionary.EnsureCapacity(0)} default, {presizedDictionary.EnsureCapacity(0)} presized.");
    }

    private static string DemonstratePool()
    {
        const int length = 257;
        const byte marker = 13;
        var allocated = BufferPoolWorkload.AllocateAndProcess(length, marker);
        var pooled = BufferPoolWorkload.RentAndProcess(ArrayPool<byte>.Shared, length, marker);
        return FormattableString.Invariant($"Allocated checksum: {allocated}. Pooled checksum: {pooled}.");
    }

    private static string DemonstrateScratchBuffer()
    {
        const int length = 16;
        return FormattableString.Invariant(
            $"Heap array sum: {ScratchBufferWorkload.UseHeapArray(length)}. Heap span sum: {ScratchBufferWorkload.UseHeapSpan(length)}. Stack span sum: {ScratchBufferWorkload.UseStackSpan(length)}.");
    }

    private static string DemonstrateBoxing()
    {
        var input = BoxingWorkload.CreateInput(16);
        return FormattableString.Invariant(
            $"Value sum: {BoxingWorkload.SumValues(input)}. Generic sum: {BoxingWorkload.SumGenerically(input)}. Object sum: {BoxingWorkload.SumWithUnboxing(input)}. Interface sum: {BoxingWorkload.SumThroughInterface(input)}.");
    }

    private static string DemonstrateInvocation()
    {
        var input = SequenceWorkload.CreateInput(16);
        var method = InvocationWorkload.ResolveBySignature(nameof(InvocationWorkload.Mix));
        var target = InvocationWorkload.BindDelegate(method);
        var expression = InvocationWorkload.CompileExpression(method);
        return FormattableString.Invariant(
            $"Direct sum: {InvocationWorkload.SumDirect(input)}. Reflection sum: {InvocationWorkload.SumWithReflection(input, method)}. Delegate sum: {InvocationWorkload.SumWithDelegate(input, target)}. Compiled expression sum: {InvocationWorkload.SumWithDelegate(input, expression)}.");
    }

    private static string DemonstrateAllocationLifetime()
    {
        const int count = 64;
        var shortLived = AllocationLifetimeWorkload.Allocate(count, AllocationLifetimeWorkload.CreateSlots(1));
        var retained = AllocationLifetimeWorkload.Allocate(count,
            AllocationLifetimeWorkload.CreateSlots(AllocationLifetimeWorkload.RetainedSlots));
        var reused = AllocationLifetimeWorkload.Reuse(count,
            AllocationLifetimeWorkload.CreateSlots(AllocationLifetimeWorkload.RetainedSlots));
        return FormattableString.Invariant($"Allocation checksums: short {shortLived}, retained {retained}, reused {reused}.");
    }

    private static string DemonstrateLargeObjectHeap()
    {
        const int length = 85_008;
        var small = new byte[4096];
        var large = new byte[length];
        var largeGeneration = GC.GetGeneration(large);
        var smallGeneration = GC.GetGeneration(small);
        var fresh = BufferPoolWorkload.AllocateRepeatedly(length);
        var reused = BufferPoolWorkload.ProcessRepeatedly(large);
        return FormattableString.Invariant(
            $"Buffer checksums: allocated {fresh}, reused {reused}. Initial generations: 4096 bytes in Gen {smallGeneration}, {length} bytes in Gen {largeGeneration}.");
    }

    private static string DemonstrateCollectorMode()
    {
        var roots = AllocationLifetimeWorkload.CreateSlots(AllocationLifetimeWorkload.RetainedSlots);
        var checksum = AllocationLifetimeWorkload.Allocate(64, roots);
        var mode = GCSettings.IsServerGC ? "Server" : "Workstation";
        return FormattableString.Invariant(
            $"Active collector: {mode}. Allocation checksum: {checksum}. A benchmark run measures both modes in separate processes.");
    }

    private static async ValueTask<string> DemonstrateTaskCompletion(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        const int input = 16;
        var task = await CompletionWorkload.CompletedTask(input);
        var valueTask = await CompletionWorkload.CompletedValueTask(input);
        var scheduledTask = await CompletionWorkload.ScheduledTaskAsync(input);
        var scheduledValueTask = await CompletionWorkload.ScheduledValueTaskAsync(input);
        return FormattableString.Invariant(
            $"Completed Task: {task}. Completed ValueTask: {valueTask}. Scheduled Task: {scheduledTask}. Scheduled ValueTask: {scheduledValueTask}.");
    }

    private static async ValueTask<string> DemonstrateAwaitOverhead(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        const int input = 16;
        var direct = await CompletionWorkload.CompletedTask(input);
        var wrapped = await CompletionWorkload.AwaitCompletedTaskAsync(input);
        var synchronous = CompletionWorkload.Complete(input);
        var pipeline = await CompletionWorkload.RunPipelineAsync(input, steps: 4);
        var wrappedPipeline = await CompletionWorkload.AwaitPipelineAsync(input, steps: 4);
        return FormattableString.Invariant(
            $"Completion sums: returned {direct}, awaited {wrapped}, synchronous {synchronous}. Pipeline sums: returned {pipeline}, awaited {wrappedPipeline}.");
    }

    private static async ValueTask<string> DemonstrateTaskScheduling(CancellationToken token)
    {
        var input = ParallelWorkload.CreateInput(16);
        var sequential = await BatchSchedulingWorkload.SequentialAsync(input, CompletionWorkload.SimulateIoAsync, token);
        var concurrent = await BatchSchedulingWorkload.ConcurrentAsync(input, CompletionWorkload.SimulateIoAsync, token);
        var bounded = await BatchSchedulingWorkload.BoundedAsync(input, CompletionWorkload.SimulateIoAsync, concurrency: 4, token);
        return FormattableString.Invariant($"Sequential sum: {sequential}. WhenAll sum: {concurrent}. Bounded sum: {bounded}.");
    }

    private static async ValueTask<string> DemonstrateParallelLoops(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var input = ParallelWorkload.CreateInput(16);
        var cpu = ParallelWorkload.Sequential(input, rounds: 256);
        var parallelCpu = ParallelWorkload.ParallelForEach(input, rounds: 256, degree: 2);
        var asynchronous = await ParallelWorkload.SequentialAsync(input, token);
        var parallelAsynchronous = await ParallelWorkload.ParallelForEachAsync(input, degree: 2, token);
        return FormattableString.Invariant(
            $"Sequential CPU sum: {cpu}. Parallel CPU sum: {parallelCpu}. Sequential async sum: {asynchronous}. Parallel async sum: {parallelAsynchronous}.");
    }

    private static string DemonstrateCounterContention()
    {
        var locked = CounterWorkload.CountWithLock(updatesPerWorker: 128, sharedCounter: true);
        var atomic = CounterWorkload.CountWithInterlocked(updatesPerWorker: 128, sharedCounter: true);
        return FormattableString.Invariant($"Lock updates: {locked}. Interlocked updates: {atomic}.");
    }

    private static async ValueTask<string> DemonstrateChannels(CancellationToken token)
    {
        var input = ParallelWorkload.CreateInput(16);
        var unbounded = await ChannelWorkload.RunAsync(input, capacity: null, ChannelWorkload.Process, token);
        var bounded = await ChannelWorkload.RunAsync(input, capacity: 8, ChannelWorkload.Process, token);
        return FormattableString.Invariant(
            $"Unbounded consumed: {unbounded.Count}, sum {unbounded.Sum}. Bounded consumed: {bounded.Count}, sum {bounded.Sum}.");
    }

    private static string DemonstrateFirstJitUse()
    {
        var input = SequenceWorkload.CreateInput(16);
        return FormattableString.Invariant(
            $"First-use checksum: {TieredCompilationWorkload.Sum(input)}. The benchmark starts a new process for each first call.");
    }

    private static string DemonstrateTieredCompilation()
    {
        var input = SequenceWorkload.CreateInput(256);
        return FormattableString.Invariant(
            $"Tiered workload checksum: {TieredCompilationWorkload.Sum(input)}. Steady-state jobs start with tiering enabled or disabled.");
    }

    private static string DemonstrateDynamicPgo()
    {
        var input = SequenceWorkload.CreateInput(16);
        var mono = DispatchWorkload.CreateReceivers(input.Length, polymorphic: false);
        var poly = DispatchWorkload.CreateReceivers(input.Length, polymorphic: true);
        return FormattableString.Invariant(
            $"Monomorphic checksum: {DispatchWorkload.SumAtCallSite(input, mono)}. Polymorphic checksum: {DispatchWorkload.SumAtCallSite(input, poly)}.");
    }

    private static string DemonstrateSimd()
    {
        var input = VectorAggregationWorkload.CreateInput(17);
        var vector = FormatVectorResult(VectorAggregationWorkload.SupportsVector, () => VectorAggregationWorkload.SumVector(input));
        var intrinsic128 = FormatVectorResult(VectorAggregationWorkload.SupportsVector128, () => VectorAggregationWorkload.SumVector128(input));
        var intrinsic256 = FormatVectorResult(VectorAggregationWorkload.SupportsVector256, () => VectorAggregationWorkload.SumVector256(input));
        return FormattableString.Invariant(
            $"Scalar checksum: {VectorAggregationWorkload.SumScalar(input)}. Vector: {vector}. Vector128: {intrinsic128}. Vector256: {intrinsic256}.");
    }

    private static string DemonstrateMethodDispatch()
    {
        var input = SequenceWorkload.CreateInput(16);
        var direct = new PrimaryRuntimeOperation();
        var receiver = DispatchWorkload.CreateReceiver(alternate: true);
        return FormattableString.Invariant(
            $"Direct checksum: {DispatchWorkload.SumDirect(input, direct)}. Static: {DispatchWorkload.SumStatic(input)}. Virtual: {DispatchWorkload.SumVirtual(input, receiver)}. Interface: {DispatchWorkload.SumInterface(input, receiver)}. Generic: {DispatchWorkload.SumGeneric(input, new ValueRuntimeOperation())}. Inline hint: {DispatchWorkload.SumWithInlineHint(input)}. No inlining: {DispatchWorkload.SumWithoutInlining(input)}.");
    }

    private static string DemonstrateDeployment()
    {
        var input = SequenceWorkload.CreateInput(256);
        return FormattableString.Invariant(
            $"Deployment checksum: {TieredCompilationWorkload.Sum(input)}. The published variants run the same kernel.");
    }

    private static string DemonstrateJsonLibraries()
    {
        var sample = (DataRow)DataFixture.Create(DataShape.Dto);
        var options = JsonDataWorkload.CreateOptions();
        var json = JsonSerializer.Serialize(sample, options);
        var roundTrip = JsonSerializer.Deserialize<DataRow>(json, options);
        return FormattableString.Invariant(
            $"JSON round trip: record {roundTrip?.Id}. The shared JSON contract: {json}");
    }

    private static string DemonstrateSourceGeneration()
    {
        var sample = DataFixture.CreateSnapshot(16);
        var type = LabJsonContext.Default.DataSnapshot;
        var payload = JsonSerializer.SerializeToUtf8Bytes(sample, type);
        var decoded = JsonSerializer.Deserialize(payload, type) ?? throw new JsonException("Expected a JSON snapshot.");
        return FormattableString.Invariant($"Generated round trip: {decoded.Groups.Sum(group => group.Items.Length)} rows, {payload.Length} UTF-8 bytes.");
    }

    private static async ValueTask<string> DemonstrateStreaming(CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.SerializeToUtf8Bytes(DataFixture.CreateRows(16), LabJsonContext.Default.DataRowArray);
        var buffered = JsonDataWorkload.ReadBuffered(payload);
        using var stream = new MemoryStream(payload, writable: false);
        var streamed = await JsonDataWorkload.ReadAsyncEnumerable(stream, cancellationToken);
        return FormattableString.Invariant($"Rows processed: buffered {buffered.Count}, streaming {streamed.Count}. Value sums: {buffered.ValueSum}, {streamed.ValueSum}.");
    }

    private static string DemonstrateUtf8()
    {
        var rows = DataFixture.CreateRows(4, unicode: true);
        var context = JsonDataWorkload.CreateUnicodeContext();
        var text = JsonSerializer.Serialize(rows, context.DataRowArray);
        var utf8 = JsonDataWorkload.WriteUtf8(rows, context);
        var result = JsonDataWorkload.ReadUtf8(utf8, context);
        return FormattableString.Invariant($"UTF-8 bytes: {utf8.Length}. UTF-16 code units: {text.Length}. Rows read: {result.Count}.");
    }

    private static async ValueTask<string> DemonstrateFileIo(CancellationToken cancellationToken)
    {
        using var fixture = new FileFixture(4096);
        var bytes = FileProcessingWorkload.ReadAllBytes(fixture.InputPath);
        var text = await FileProcessingWorkload.ReadFileStreamAsync(fixture.InputPath, 4096, cancellationToken);
        await FileProcessingWorkload.WriteFileStreamAsync(fixture.OutputPath, fixture.Payload, 4096, cancellationToken);
        var written = FileProcessingWorkload.ReadAllBytes(fixture.OutputPath);
        return FormattableString.Invariant($"File bytes verified: {written.Length}. Input checksums: buffered {bytes.Sum}, async {text.Sum}. Output checksum: {written.Sum}.");
    }

    private static string DemonstrateBinarySchema()
    {
        var snapshot = DataFixture.CreateSnapshot(16);
        var type = LabJsonContext.Default.DataSnapshot;
        var json = JsonSerializer.SerializeToUtf8Bytes(snapshot, type);
        var decoded = JsonSerializer.Deserialize(json, type) ?? throw new JsonException("Expected a JSON snapshot.");
        return FormattableString.Invariant($"Shared snapshot rows: {decoded.Groups.Sum(group => group.Items.Length)}. JSON payload: {json.Length} UTF-8 bytes. The measurement compares JSON and Protocol Buffers on this schema.");
    }

    private static string FormatVectorResult(bool supported, Func<long> sum) =>
        supported ? sum().ToString(CultureInfo.InvariantCulture) : "NOT SUPPORTED";
}
