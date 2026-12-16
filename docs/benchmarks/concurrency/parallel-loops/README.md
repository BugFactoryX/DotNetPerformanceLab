# Sequential and parallel loops

## Problem statement

Where do sequential and parallel loops cross over as work per batch and concurrency change?

## Technical background

A parallel loop partitions input and schedules worker bodies. Degree is a cap, with actual parallelism also constrained by the scheduler and available CPUs.

## Implementations

The CPU group compares a sequential indexed loop and `Parallel.ForEach` on the same transform. The async group compares a sequential await loop and `Parallel.ForEachAsync` on inputs that yield before completing. Both groups generate inputs with `(17 * index + 3) & 4095`. Each variant gives every item its own output slot and reduces the completed results. [Workload](../../../../src/DotNetPerformanceLab.Workloads/Concurrency/ParallelWorkload.cs) · [CPU loop benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Concurrency/ParallelCpuBenchmarks.cs) · [Asynchronous loop benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Concurrency/ParallelAsyncBenchmarks.cs)

## Benchmark methodology

`Sequential` is the baseline in each group. The CPU group processes 16 or 512 items with 256 arithmetic rounds each. The simulated async group processes 16 or 64 items. Degree two or four caps the parallel variants. The sequential baseline is repeated for each degree to match the BenchmarkDotNet parameter groups, with degree unused in its loop. The standard Release jobs run out of process. MemoryDiagnoser reports managed bytes and collection counts. Runtime settings appear in the child process log. [Equivalence and lifecycle tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/ParallelWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo concurrency.parallel-loops
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run concurrency.parallel-loops --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md). The CLI reports the artifact directory. [Measurement guide](../../../MEASUREMENT.md) · [Benchmark catalog](../../../BENCHMARK_INDEX.md)

## Actual measured results

BenchmarkDotNet standard run `20261215T155756083Z-832de9132ea646be8b3cb875da010a88` ran on 2026-12-15 15:57:56–16:00:37 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, an 11th Gen Intel(R) Core(TM) i7-11800H @ 2.30GHz, 15.49 GiB visible RAM, SDK 10.0.405, runtime .NET 10.0.16, Release `net10.0` and BenchmarkDotNet 0.15.8.

Source SHA-256 `b062256aec4f9abd3421f5f231d5fdcc08781bc9d80e56cc39aa837971999624`. Each case used 6–9 warmups and 18 actual iterations, retaining 16–18 samples. See `artifacts/runs/20261215T155756083Z-832de9132ea646be8b3cb875da010a88/` for the manifest, complete JSON, Markdown report, native observations and checksums.

The generated processes logged **Workstation GC** with 16 logical processors, worker min/max 16/32767, I/O min/max 1/1000 and Interactive latency mode. Worker bounds are the configured thread-pool limits. The workload's concurrency is described above.

Time and allocation are per reported operation. Error is the BenchmarkDotNet confidence interval half-width. Ratio divides Mean by the baseline Mean for the same parameters. GC columns count collections per 1,000 operations. Throughput divides completed units by Mean in seconds.

### CPU loop

The reported operation is **batch processed**. Throughput is in **items per second**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | Throughput/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16, Degree=2 | Sequential (baseline) | 6,281 | 6,082 | 483.5 | 517.4 | 1 | 88 | 0 | 0 | 0 | 2,547,000 | 18 |
| Size=16, Degree=2 | ParallelForEach | 8,035 | 7,652 | 1,573 | 1,615 | 1.279 | 1,960 | 0.1482 | 0 | 0 | 1,991,000 | 17 |
| Size=16, Degree=4 | Sequential (baseline) | 8,817 | 8,412 | 1,394 | 1,369 | 1 | 88 | 0 | 0 | 0 | 1,815,000 | 16 |
| Size=16, Degree=4 | ParallelForEach | 25,560 | 24,180 | 4,941 | 5,287 | 2.899 | 2,328 | 0 | 0 | 0 | 626,000 | 18 |
| Size=512, Degree=2 | Sequential (baseline) | 254,500 | 263,800 | 32,810 | 32,220 | 1 | 2,072 | 0 | 0 | 0 | 2,012,000 | 16 |
| Size=512, Degree=2 | ParallelForEach | 374,200 | 385,300 | 38,640 | 41,340 | 1.47 | 3,944 | 0 | 0 | 0 | 1,368,000 | 18 |
| Size=512, Degree=4 | Sequential (baseline) | 337,900 | 330,500 | 40,220 | 43,040 | 1 | 2,072 | 0 | 0 | 0 | 1,515,000 | 18 |
| Size=512, Degree=4 | ParallelForEach | 79,260 | 74,160 | 12,620 | 12,960 | 0.2346 | 4,370 | 0.3247 | 0 | 0 | 6,460,000 | 17 |

### Asynchronous loop

The reported operation is **batch processed**. Throughput is in **items per second**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | Throughput/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16, Degree=2 | Sequential (baseline) | 58,530 | 58,850 | 3,745 | 3,845 | 1 | 1,940 | 0 | 0 | 0 | 273,400 | 17 |
| Size=16, Degree=2 | ParallelForEachAsync | 62,290 | 60,990 | 8,063 | 8,627 | 1.064 | 4,776 | 0.3634 | 0 | 0 | 256,900 | 18 |
| Size=16, Degree=4 | Sequential (baseline) | 53,360 | 52,070 | 4,109 | 4,397 | 1 | 1,933 | 0 | 0 | 0 | 299,800 | 18 |
| Size=16, Degree=4 | ParallelForEachAsync | 88,910 | 92,930 | 16,440 | 17,590 | 1.666 | 5,030 | 0.3405 | 0 | 0 | 180,000 | 18 |
| Size=64, Degree=2 | Sequential (baseline) | 99,930 | 99,840 | 5,440 | 5,587 | 1 | 7,144 | 0.4252 | 0 | 0 | 640,400 | 17 |
| Size=64, Degree=2 | ParallelForEachAsync | 106,800 | 105,800 | 10,040 | 10,310 | 1.069 | 16,208 | 1.153 | 0 | 0 | 599,100 | 17 |
| Size=64, Degree=4 | Sequential (baseline) | 107,600 | 106,000 | 7,596 | 8,128 | 1 | 7,144 | 0 | 0 | 0 | 595,000 | 18 |
| Size=64, Degree=4 | ParallelForEachAsync | 123,100 | 123,100 | 6,519 | 6,695 | 1.144 | 17,654 | 1.196 | 0 | 0 | 519,900 | 17 |

## Result interpretation

At degree four, the CPU loop with 16 items took 8.817 µs sequentially and 25.56 µs in parallel. With 512 items, the same comparison was 337.9 µs and 79.26 µs, or 1,515,000 and 6,460,000 items/s. At the same degree cap with 64 simulated asynchronous items, the means were 107.6 µs and 123.1 µs. BenchmarkDotNet flagged 1 case with short iterations and 3 cases with possible multimodality during this run.

## Memory and CPU considerations

MemoryDiagnoser measures process-wide collections and precise managed allocation, including allocations by thread-pool workers. The complete CLI invocation used 296.5 user CPU seconds and 118.8 system CPU seconds over 161.5 elapsed seconds. That scope includes the benchmark orchestration and child processes. [BenchmarkDotNet allocation source](https://github.com/dotnet/BenchmarkDotNet/blob/v0.15.8/src/BenchmarkDotNet/Engines/GcStats.cs)

## Trade-offs

Parallel execution introduces partitioning and scheduling overhead. The crossover depends on per-item work, the degree cap, available CPUs and scheduling. The async sample measures continuations and a deterministic transform with simulated I/O.

## Common mistakes

Include the same reduction and output allocation in both variants. Compare elapsed loop time with throughput at the same input count.

## When to use

Try CPU parallelism for sufficiently costly independent items, and use asynchronous loops for operations that can release a worker while pending.

## Further reading

[Parallel.ForEachAsync](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.parallel.foreachasync)
