# Workstation and Server garbage collection

## Problem statement

How does collector choice affect the same allocator at two batch sizes?

## Technical background

Collector mode is selected at process startup. Server GC can use multiple heaps and dedicated collection workers when the process has multiple available CPUs.

## Implementations

The Workstation and Server jobs allocate and checksum the same cells with the same 64-slot ring. The CLI demonstration reports the currently active collector. The benchmark host selects collector modes at process startup and checks `GCSettings.IsServerGC` inside each generated process before measuring. [Workload](../../../../src/DotNetPerformanceLab.Workloads/GarbageCollection/AllocationLifetimeWorkload.cs) · [Collector mode benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/GarbageCollection/GcModeBenchmarks.cs)

## Benchmark methodology

`Workstation` is the baseline job for both 64 and 4,096 new objects per operation. The jobs use separate generated processes. Native stdout captures the effective collector and thread pool configuration. A collector mismatch fails setup. The benchmark records elapsed time, managed allocation and collection counts. Throughput derives from completed cell updates per elapsed operation. The standard Release jobs run out of process. MemoryDiagnoser reports managed bytes and collection counts. Runtime settings appear in the child process log. [Equivalence and lifecycle tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/GarbageCollectionWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo gc.collector-mode
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run gc.collector-mode --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md). The CLI reports the artifact directory. [Measurement guide](../../../MEASUREMENT.md) · [Benchmark catalog](../../../BENCHMARK_INDEX.md)

## Actual measured results

BenchmarkDotNet standard run `20261215T154954849Z-042896df34064902a404256c86da1ef5` ran on 2026-12-15 15:49:54–15:51:03 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, an 11th Gen Intel(R) Core(TM) i7-11800H @ 2.30GHz, 15.49 GiB visible RAM, SDK 10.0.405, runtime .NET 10.0.16, Release `net10.0` and BenchmarkDotNet 0.15.8.

Source SHA-256 `b062256aec4f9abd3421f5f231d5fdcc08781bc9d80e56cc39aa837971999624`. Each case used 7–9 warmups and 18 actual iterations, retaining 16–18 samples. See `artifacts/runs/20261215T154954849Z-042896df34064902a404256c86da1ef5/` for the manifest, complete JSON, Markdown report, native observations and checksums.

The generated processes logged **Server GC** with 16 logical processors, worker min/max 16/32767, I/O min/max 1/1000 and Interactive latency mode and **Workstation GC** with 16 logical processors, worker min/max 16/32767, I/O min/max 1/1000 and Interactive latency mode. Worker bounds are the configured thread-pool limits. The workload's concurrency is described above.

Time and allocation are per reported operation. Error is the BenchmarkDotNet confidence interval half-width. Ratio divides Mean by the baseline Mean for the same parameters. GC columns count collections per 1,000 operations. Throughput divides completed units by Mean in seconds.

### Collector mode

The reported operation is **allocation batch**. Throughput is in **cell updates per second**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | Throughput/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Allocations=64 | Workstation (baseline) | 408.3 | 409.9 | 25.7 | 27.5 | 1 | 1,536 | 0.1216 | 0 | 0 | 156,700,000 | 18 |
| Allocations=64 | Server | 577.3 | 566.4 | 40.83 | 41.93 | 1.414 | 1,536 | 0.04076 | 0 | 0 | 110,900,000 | 17 |
| Allocations=4096 | Workstation (baseline) | 52,650 | 50,670 | 11,430 | 12,230 | 1 | 98,304 | 7.754 | 0 | 0 | 77,790,000 | 18 |
| Allocations=4096 | Server | 85,380 | 76,630 | 29,710 | 29,180 | 1.621 | 98,304 | 2.461 | 0 | 0 | 47,970,000 | 16 |

## Result interpretation

The 64-update batch took 408.3 ns with Workstation and 577.3 ns with Server GC. The 4,096-update batch took 52.65 µs and 85.38 µs, respectively, or 77,790,000 and 47,970,000 updates/s. The latter Workstation and Server cases allocated 98,304 and 98,304 B per batch. The Gen 0 collection rates were 7.754 and 2.461 per 1,000 batches. BenchmarkDotNet flagged 1 case with possible multimodality during this run.

## Memory and CPU considerations

MemoryDiagnoser measures process-wide collections and precise managed allocation, including allocations by thread-pool workers. The complete CLI invocation used 119.9 user CPU seconds and 27.07 system CPU seconds over 68.83 elapsed seconds. That scope includes the benchmark orchestration and child processes. [BenchmarkDotNet allocation source](https://github.com/dotnet/BenchmarkDotNet/blob/v0.15.8/src/BenchmarkDotNet/Engines/GcStats.cs)

## Trade-offs

Server and Workstation GC may use different heap counts and CPU time. The case tests one serial allocator and a short ring. Larger workloads, other background activity, CPU limits and pause budgets can change the decision.

## Common mistakes

Confirm the collector inside every benchmark child. Reconcile collection counts with completed updates and time per batch.

## When to use

Use this comparison to form a hypothesis for a representative application allocation and pause workload.

## Further reading

[GC runtime configuration](https://learn.microsoft.com/en-us/dotnet/core/runtime-config/garbage-collector)
