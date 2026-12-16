namespace DotNetPerformanceLab.Benchmarks.Micro.Concurrency;

[MemoryDiagnoser]
public class SuspendedTaskBenchmarks
{
    [Params(16, 256)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp() => RuntimeEvidence.Record();

    [Benchmark(Baseline = true)]
    public Task<int> TaskCompletion() => CompletionWorkload.ScheduledTaskAsync(Size);

    [Benchmark]
    public ValueTask<int> ValueTaskCompletion() => CompletionWorkload.ScheduledValueTaskAsync(Size);
}
