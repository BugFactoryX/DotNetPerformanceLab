# Allocation pressure and object lifetime

## Problem statement

How much does allocating new short-lived cells cost, and how does retaining 64 cells across batches change GC behavior?

## Technical background

Reachable objects can survive and move to older generations. Replacing a reference in the ring releases that particular reference, assuming the cell has no other owners.

## Implementations

Short-lived cells are replaced in a one-slot ring. The retained variant keeps references in a 64-slot ring across invocations. Both allocate a new cell per update. The reuse variant mutates 64 cells created during setup. Each batch generates values from 1 to the update count, and every variant returns the same sum. [Workload](../../../../src/DotNetPerformanceLab.Workloads/GarbageCollection/AllocationLifetimeWorkload.cs) · [Allocation lifetime benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/GarbageCollection/AllocationLifetimeBenchmarks.cs)

## Benchmark methodology

`ShortLifetime` is the baseline. Each operation runs 64 or 4,096 updates with setup outside measurement. Cleanup records how many of the remaining rooted cells occupy each generation. That observation describes those roots at cleanup. It does not estimate the live heap, peak memory or promotion rate. The standard Release jobs run out of process. MemoryDiagnoser reports managed bytes and collection counts. Runtime settings appear in the child process log. [Equivalence and lifecycle tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/GarbageCollectionWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo gc.allocation-lifetime
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run gc.allocation-lifetime --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md). The CLI reports the artifact directory. [Measurement guide](../../../MEASUREMENT.md) · [Benchmark catalog](../../../BENCHMARK_INDEX.md)

## Actual measured results

BenchmarkDotNet standard run `20261215T154637275Z-4bb68667602a4f719eff6301734e76a5` ran on 2026-12-15 15:46:37–15:47:57 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, an 11th Gen Intel(R) Core(TM) i7-11800H @ 2.30GHz, 15.49 GiB visible RAM, SDK 10.0.405, runtime .NET 10.0.16, Release `net10.0` and BenchmarkDotNet 0.15.8.

Source SHA-256 `b062256aec4f9abd3421f5f231d5fdcc08781bc9d80e56cc39aa837971999624`. Each case used 6–9 warmups and 18 actual iterations, retaining 15–18 samples. See `artifacts/runs/20261215T154637275Z-4bb68667602a4f719eff6301734e76a5/` for the manifest, complete JSON, Markdown report, native observations and checksums.

The generated processes logged **Workstation GC** with 16 logical processors, worker min/max 16/32767, I/O min/max 1/1000 and Interactive latency mode. Worker bounds are the configured thread-pool limits. The workload's concurrency is described above.

Time and allocation are per reported operation. Error is the BenchmarkDotNet confidence interval half-width. Ratio divides Mean by the baseline Mean for the same parameters. GC columns count collections per 1,000 operations. Throughput divides completed units by Mean in seconds.

### Allocation lifetime

The reported operation is **allocation batch**. Throughput is in **cell updates per second**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | Throughput/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Allocations=64 | ShortLifetime (baseline) | 396.9 | 396.3 | 29.08 | 27.2 | 1 | 1,536 | 0.1223 | 0 | 0 | 161,200,000 | 15 |
| Allocations=64 | RetainedRing | 522.8 | 485.2 | 116.6 | 119.7 | 1.317 | 1,536 | 0.1221 | 0 | 0 | 122,400,000 | 17 |
| Allocations=64 | ReusedRing | 94.83 | 103 | 24 | 25.68 | 0.2389 | 0 | 0 | 0 | 0 | 674,900,000 | 18 |
| Allocations=4096 | ShortLifetime (baseline) | 42,060 | 42,820 | 5,013 | 4,689 | 1 | 98,304 | 7.605 | 0 | 0 | 97,390,000 | 15 |
| Allocations=4096 | RetainedRing | 43,320 | 42,110 | 6,880 | 7,362 | 1.03 | 98,304 | 7.813 | 0 | 0 | 94,550,000 | 18 |
| Allocations=4096 | ReusedRing | 3,042 | 2,952 | 173 | 177.6 | 0.07233 | 0 | 0 | 0 | 0 | 1,347,000,000 | 17 |

## Result interpretation

At 4,096 updates, the short and retained rings allocated 98,304 and 98,304 B per batch, respectively. Their means were 42.06 µs and 43.32 µs, giving 2,229 and 2,164 MiB/s of managed allocation. Reuse measured 3.042 µs and 0 B per batch. At cleanup `ShortLifetime` retained 1 rooted cells (Gen 0 1, Gen 1 0, Gen 2 0), `RetainedRing` retained 64 rooted cells (Gen 0 64, Gen 1 0, Gen 2 0), and `ReusedRing` retained 64 rooted cells (Gen 0 0, Gen 1 0, Gen 2 64). These counts describe the occupied ring slots in each child process. BenchmarkDotNet flagged 1 case with possible multimodality during this run.

## Memory and CPU considerations

MemoryDiagnoser measures process-wide collections and precise managed allocation, including allocations by thread-pool workers. The complete CLI invocation used 88.7 user CPU seconds and 5.791 system CPU seconds over 80.01 elapsed seconds. That scope includes the benchmark orchestration and child processes. [BenchmarkDotNet allocation source](https://github.com/dotnet/BenchmarkDotNet/blob/v0.15.8/src/BenchmarkDotNet/Engines/GcStats.cs)

## Trade-offs

Changing the number of roots can change collector behavior even when allocated bytes per batch are equal. Reuse trades a fixed set of long-lived cells and ownership constraints for fewer new allocations. Only reuse cells while callers cannot observe a previous value.

## Common mistakes

Measure allocation volume and rooted generation counts separately. Cleanup sees only slots still occupied when the sample ends.

## When to use

Consider reuse for frequently updated, exclusively owned cells. Consider fresh allocation when independent ownership or lifetimes are more important.

## Further reading

[GC fundamentals](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/fundamentals)
