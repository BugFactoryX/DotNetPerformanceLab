namespace DotNetPerformanceLab.Workloads.Concurrency;

public static class CounterWorkload
{
    public const int Workers = 4;
    public const int MaxUpdatesPerWorker = 4096;

    public static int CountWithLock(int updatesPerWorker, bool sharedCounter) =>
        Count(updatesPerWorker, sharedCounter, useMonitor: true);

    public static int CountWithInterlocked(int updatesPerWorker, bool sharedCounter) =>
        Count(updatesPerWorker, sharedCounter, useMonitor: false);

    private static int Count(int updatesPerWorker, bool sharedCounter, bool useMonitor)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(updatesPerWorker);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(updatesPerWorker, MaxUpdatesPerWorker);
        var counters = Enumerable.Range(0, sharedCounter ? 1 : Workers).Select(static _ => new Counter()).ToArray();
        var options = new ParallelOptions { MaxDegreeOfParallelism = Workers };
        var loop = Parallel.For(0, Workers, options, worker =>
        {
            var counter = counters[sharedCounter ? 0 : worker];
            if (useMonitor)
            {
                for (var update = 0; update < updatesPerWorker; update++)
                {
                    lock (counter)
                    {
                        counter.Value++;
                    }
                }
            }
            else
            {
                for (var update = 0; update < updatesPerWorker; update++)
                {
                    Interlocked.Increment(ref counter.Value);
                }
            }
        });
        if (!loop.IsCompleted)
        {
            throw new InvalidOperationException("The counter batch did not complete.");
        }

        return counters.Sum(static counter => counter.Value);
    }

    private sealed class Counter
    {
        public int Value;
    }
}
