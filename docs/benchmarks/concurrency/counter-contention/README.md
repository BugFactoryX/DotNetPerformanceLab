# Lock and Interlocked under contention

## Problem statement

How does sharing a counter change the cost of incrementing it under a lock or with an atomic instruction?

## Technical background

Both techniques prevent lost updates. Contended access can cause synchronization waits or cache-line transfers between active workers.

## Implementations

Both variants perform the same increments and sum the counters after four parallel worker bodies finish. `MonitorLock` synchronizes each update through the counter object. `InterlockedIncrement` atomically updates the same integer. Private counters remove shared-object contention. Shared mode assigns all four bodies the same counter. [Workload](../../../../src/DotNetPerformanceLab.Workloads/Concurrency/CounterWorkload.cs) · [Counter updates benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Concurrency/CounterBenchmarks.cs)

## Benchmark methodology

`MonitorLock` is the baseline. One batch performs 128 or 4,096 increments per worker. The scheduler can run up to four bodies concurrently. Private counters may still share cache lines and shared mode depends on actual worker overlap. Tests verify the exact total after all updates. The standard Release jobs run out of process. MemoryDiagnoser reports managed bytes and collection counts. Runtime settings appear in the child process log. [Equivalence and lifecycle tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/CounterWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo concurrency.counter-contention
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run concurrency.counter-contention --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md). The CLI reports the artifact directory. [Measurement guide](../../../MEASUREMENT.md) · [Benchmark catalog](../../../BENCHMARK_INDEX.md)

## Actual measured results

BenchmarkDotNet standard run `20261215T160038075Z-8f8fdb91f918443299d8f30d11bb9ba9` ran on 2026-12-15 16:00:38–16:02:29 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, an 11th Gen Intel(R) Core(TM) i7-11800H @ 2.30GHz, 15.49 GiB visible RAM, SDK 10.0.405, runtime .NET 10.0.16, Release `net10.0` and BenchmarkDotNet 0.15.8.

Source SHA-256 `b062256aec4f9abd3421f5f231d5fdcc08781bc9d80e56cc39aa837971999624`. Each case used 6–9 warmups and 18 actual iterations, retaining 16–18 samples. See `artifacts/runs/20261215T160038075Z-8f8fdb91f918443299d8f30d11bb9ba9/` for the manifest, complete JSON, Markdown report, native observations and checksums.

The generated processes logged **Workstation GC** with 16 logical processors, worker min/max 16/32767, I/O min/max 1/1000 and Interactive latency mode. Worker bounds are the configured thread-pool limits. The workload's concurrency is described above.

Time and allocation are per reported operation. Error is the BenchmarkDotNet confidence interval half-width. Ratio divides Mean by the baseline Mean for the same parameters. GC columns count collections per 1,000 operations. Throughput divides completed units by Mean in seconds.

### Counter updates

The reported operation is **counter batch**. Throughput is in **increments per second**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | Throughput/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| UpdatesPerWorker=128, SharedCounter=false | MonitorLock (baseline) | 72,970 | 70,170 | 12,710 | 13,600 | 1 | 2,311 | 0 | 0 | 0 | 7,017,000 | 18 |
| UpdatesPerWorker=128, SharedCounter=false | InterlockedIncrement | 43,460 | 42,280 | 9,143 | 9,783 | 0.5956 | 2,286 | 0.112 | 0 | 0 | 11,780,000 | 18 |
| UpdatesPerWorker=128, SharedCounter=true | MonitorLock (baseline) | 39,230 | 38,940 | 2,014 | 1,978 | 1 | 2,247 | 0.1628 | 0 | 0 | 13,050,000 | 16 |
| UpdatesPerWorker=128, SharedCounter=true | InterlockedIncrement | 31,860 | 31,070 | 3,980 | 4,258 | 0.8122 | 2,195 | 0.1162 | 0 | 0 | 16,070,000 | 18 |
| UpdatesPerWorker=4096, SharedCounter=false | MonitorLock (baseline) | 836,500 | 830,900 | 40,400 | 43,220 | 1 | 2,444 | 0 | 0 | 0 | 19,590,000 | 18 |
| UpdatesPerWorker=4096, SharedCounter=false | InterlockedIncrement | 186,400 | 173,200 | 36,520 | 37,500 | 0.2229 | 2,389 | 0 | 0 | 0 | 87,880,000 | 17 |
| UpdatesPerWorker=4096, SharedCounter=true | MonitorLock (baseline) | 956,300 | 938,100 | 51,660 | 53,050 | 1 | 2,334 | 0 | 0 | 0 | 17,130,000 | 17 |
| UpdatesPerWorker=4096, SharedCounter=true | InterlockedIncrement | 235,900 | 222,000 | 40,550 | 43,390 | 0.2467 | 2,318 | 0 | 0 | 0 | 69,460,000 | 18 |

## Result interpretation

With 4,096 increments per worker, lock and atomic update took 836.5 µs and 186.4 µs with private counters. With one shared counter they took 956.3 µs and 235.9 µs. Observed throughput for the shared counter was 17,130,000 and 69,460,000 increments/s, respectively. Each batch completed exactly 16,384 updates in the equivalent workload. BenchmarkDotNet flagged 3 cases with possible multimodality during this run.

## Memory and CPU considerations

MemoryDiagnoser measures process-wide collections and precise managed allocation, including allocations by thread-pool workers. The complete CLI invocation used 269.9 user CPU seconds and 66.04 system CPU seconds over 111.2 elapsed seconds. That scope includes the benchmark orchestration and child processes. [BenchmarkDotNet allocation source](https://github.com/dotnet/BenchmarkDotNet/blob/v0.15.8/src/BenchmarkDotNet/Engines/GcStats.cs)

## Trade-offs

An atomic increment fits a single counter. A lock can protect a larger critical section with compound invariants. Scheduling overhead and cache effects both contribute to the elapsed batch time.

## Common mistakes

Treat the shared/private configuration as a contention topology. A degree cap of four alone does not establish that four threads ran at once.

## When to use

Choose Interlocked for a supported isolated update. Use a critical section when several fields must change as one operation.

## Further reading

[Interlocked.Increment](https://learn.microsoft.com/en-us/dotnet/api/system.threading.interlocked.increment)
