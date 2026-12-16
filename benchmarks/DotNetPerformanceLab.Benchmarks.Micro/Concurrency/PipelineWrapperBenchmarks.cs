namespace DotNetPerformanceLab.Benchmarks.Micro.Concurrency;

[MemoryDiagnoser]
public class PipelineWrapperBenchmarks
{
    [Params(1, 4)]
    public int Steps { get; set; }

    [GlobalSetup]
    public void SetUp() => RuntimeEvidence.Record();

    [Benchmark(Baseline = true)]
    public Task<int> ReturnTask() => CompletionWorkload.RunPipelineAsync(53, Steps);

    [Benchmark]
    public Task<int> AwaitTask() => CompletionWorkload.AwaitPipelineAsync(53, Steps);
}
