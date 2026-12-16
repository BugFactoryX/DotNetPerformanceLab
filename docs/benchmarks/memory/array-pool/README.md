# Array allocation and pooled buffers

## Problem statement

Measure the cost of obtaining, using and clearing a buffer and the cost of using a buffer that is already retained.

## Implementations

The lifecycle baseline allocates a fresh byte array for each operation. The pooled path rents from `ArrayPool<byte>.Shared`, takes the requested slice, fills it and reads samples from it. A `finally` block returns the original array to the same pool with `clearArray: true`. In the reuse group both buffers are acquired during setup; cleanup returns the leased array. [Workload](../../../../src/DotNetPerformanceLab.Workloads/Memory/BufferPoolWorkload.cs) · [Benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Memory/BufferLifecycleBenchmarks.cs)

## Benchmark methodology

The requested sizes are 257 and 131,073 bytes. Only the requested span participates in the common fill-and-sample work. Lifecycle cases time a batch of one or eight independent acquisitions, including the pool return and applicable clearing. Reuse cases time eight passes on an existing array or lease and normalize to one pass. Each pass uses a deterministic marker and the benchmark consumes the combined result. The standard profile measures in a separate Release process and records managed allocation and GC counts through MemoryDiagnoser. [Equivalence tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/BufferPoolWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo memory.array-pool
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run memory.array-pool --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md). The CLI reports the artifact directory. See the [measurement guide](../../../MEASUREMENT.md) for the run profiles.

## Actual measured results

BenchmarkDotNet standard run `20261215T144107425Z-8ca5a4d132ca4f19b14dffb6ababaa97` ran on 2026-12-15 14:41:07–14:43:31 UTC. Environment was Ubuntu 24.04.5 LTS in Docker on WSL2, an Intel Core i7-11800H, 15.49 GiB visible RAM, SDK 10.0.405, runtime .NET 10.0.16, Release `net10.0` and BenchmarkDotNet 0.15.8.

Source SHA-256 `3f0eb5c515b3fc69258ce7aa39cc86fdbae9491a1ba9fb9fe4524727c468a524`. Each case used 6–9 warmups and 18 actual iterations, retaining 16–18 samples. See `artifacts/runs/20261215T144107425Z-8ca5a4d132ca4f19b14dffb6ababaa97/` for the manifest, full JSON, Markdown report, native observations and checksums.

Time and allocation are per reported operation. Error is the BenchmarkDotNet confidence interval half-width. Ratio divides Mean by the baseline Mean for the same parameters. GC columns count collections per 1,000 operations.

### Buffer lifecycle

The reported unit is **buffer batch**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Length=257, Repetitions=1 | Allocate (baseline) | 55.57 | 56.21 | 11.93 | 12.77 | 1 | 288 | 0.02289 | 0 | 0 | 18 |
| Length=257, Repetitions=1 | RentAndClearOnReturn | 19.29 | 19.17 | 1.116 | 1.096 | 0.3471 | 0 | 0 | 0 | 0 | 16 |
| Length=257, Repetitions=8 | Allocate (baseline) | 262.4 | 273.9 | 36.87 | 39.45 | 1 | 2,304 | 0.1827 | 0 | 0 | 18 |
| Length=257, Repetitions=8 | RentAndClearOnReturn | 145.6 | 146.2 | 4.4 | 4.321 | 0.5548 | 0 | 0 | 0 | 0 | 16 |
| Length=131073, Repetitions=1 | Allocate (baseline) | 40,810 | 40,850 | 2,084 | 2,140 | 1 | 131,118 | 41.6 | 41.6 | 41.6 | 17 |
| Length=131073, Repetitions=1 | RentAndClearOnReturn | 6,040 | 6,061 | 190.8 | 204.1 | 0.148 | 0 | 0 | 0 | 0 | 18 |
| Length=131073, Repetitions=8 | Allocate (baseline) | 425,000 | 395,000 | 96,900 | 103,700 | 1 | 1,048,944 | 331.7 | 331.7 | 331.7 | 18 |
| Length=131073, Repetitions=8 | RentAndClearOnReturn | 57,590 | 56,230 | 4,327 | 4,630 | 0.1355 | 0 | 0 | 0 | 0 | 18 |

### Buffer reuse

The reported unit is **buffer pass in a batch of eight**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Length=257 | RetainedArray (baseline) | 3.628 | 3.6 | 0.4664 | 0.479 | 1 | 0 | 0 | 0 | 0 | 17 |
| Length=257 | RetainedLease | 3.62 | 3.638 | 0.2283 | 0.2345 | 0.998 | 0 | 0 | 0 | 0 | 17 |
| Length=131073 | RetainedArray (baseline) | 2,746 | 2,746 | 78.23 | 76.83 | 1 | 0 | 0 | 0 | 0 | 16 |
| Length=131073 | RetainedLease | 3,231 | 3,125 | 317.6 | 339.8 | 1.177 | 0 | 0 | 0 | 0 | 18 |

## Result interpretation

For the 131,073-byte request and eight acquisitions, fresh allocation took 425 µs and allocated 1,048,944 B per batch. Renting and clearing on return took 57.59 µs and allocated 0 B. The pre-acquired variants measured 2.746 µs and 3.231 µs per pass, with 0 and 0 managed B per pass. The latter figures cover buffer use after setup. BenchmarkDotNet flagged 3 cases for possible multimodality in this session.

Pooling may reduce repeated allocation while adding pool access and clearing work. The longer-lived group isolates buffer use after acquisition.

## CPU and memory considerations

The rented array can exceed the requested length. Clearing a retained array can touch the whole rented capacity, while the timed fill processes the requested slice. The fresh-allocation path uses private, zero-initialized arrays. [ArrayPool.Return](https://learn.microsoft.com/en-us/dotnet/api/system.buffers.arraypool-1.return?view=net-10.0)

## Trade-offs

A pool exchanges some retained memory and buffer ownership constraints for reuse. The lifecycle figures follow the standard warmups, so they describe a warm shared pool. The first rent from a cold pool can allocate. `MemoryDiagnoser` reports managed allocations during the timed operation. Pool residency and shared-process contention need separate measurements.

## Common mistakes

Avoid reading uninitialized rented contents, processing beyond the requested length, returning a slice copy, or using a buffer after returning it.

## When to use

Consider pooling for temporary buffers on recurring paths, especially when large allocations and GC activity dominate.

## When not to use

Prefer a private buffer when ownership crosses a boundary that cannot enforce timely return or when pool lifetime and clearing costs outweigh allocation savings.
