namespace DotNetPerformanceLab.Benchmarks.Micro.Concurrency;

[MemoryDiagnoser]
public class CounterBenchmarks
{
    [Params(128, CounterWorkload.MaxUpdatesPerWorker)]
    public int UpdatesPerWorker { get; set; }

    [Params(false, true)]
    public bool SharedCounter { get; set; }

    [GlobalSetup]
    public void SetUp() => RuntimeEvidence.Record();

    [Benchmark(Baseline = true)]
    public int MonitorLock() => CounterWorkload.CountWithLock(UpdatesPerWorker, SharedCounter);

    [Benchmark]
    public int InterlockedIncrement() => CounterWorkload.CountWithInterlocked(UpdatesPerWorker, SharedCounter);
}
