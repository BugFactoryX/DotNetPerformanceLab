namespace DotNetPerformanceLab.Benchmarks.Micro.Concurrency;

[MemoryDiagnoser]
public class CompletedWrapperBenchmarks
{
    [Params(16, 256)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp() => RuntimeEvidence.Record();

    [Benchmark(Baseline = true)]
    public Task<int> ReturnTask() => CompletionWorkload.CompletedTask(Size);

    [Benchmark]
    public Task<int> AwaitTask() => CompletionWorkload.AwaitCompletedTaskAsync(Size);

    [Benchmark]
    public int Synchronous() => CompletionWorkload.Complete(Size);
}
