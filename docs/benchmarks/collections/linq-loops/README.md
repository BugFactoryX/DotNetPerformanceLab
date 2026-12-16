# Sequence iteration and LINQ

## Problem statement

Compare direct iteration with LINQ when filtering, transforming or summing an array of integers.

## Implementations

The `for` loop is the baseline in each group. In the filter group, LINQ `Where(...).ToArray()` and loops that collect matches then materialize an array preserve the same order. The projection group compares `Select(...).ToArray()` with loops that write directly into an exact-length result array. The aggregate group compares the `Sum` selector overload with loops that accumulate into the same 64-bit total. [Workload](../../../../src/DotNetPerformanceLab.Workloads/Collections/SequenceWorkload.cs) · [Benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Collections/SequenceFilteringBenchmarks.cs)

## Benchmark methodology

Use arrays of 16 or 4,096 integers generated as `(index * 17 + 3) & 4095`. The predicate selects multiples of four and the projection uses unchecked `3 * input + 1`. Filtering and projection each time a completed output array, including materialization. The separate sum group times one complete scalar result. Setup creates the input before timing. The standard profile measures in a separate Release process and records managed allocation and GC counts through MemoryDiagnoser. [Equivalence tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/SequenceWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo collections.linq-loops
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run collections.linq-loops --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md). The CLI reports the artifact directory. See the [measurement guide](../../../MEASUREMENT.md) for the run profiles.

## Actual measured results

BenchmarkDotNet standard run `20261215T143049036Z-b6e7c268817d4221bd44743eb4b4aaba` ran on 2026-12-15 14:30:49–14:34:40 UTC. Environment was Ubuntu 24.04.5 LTS in Docker on WSL2, an Intel Core i7-11800H, 15.49 GiB visible RAM, SDK 10.0.405, runtime .NET 10.0.16, Release `net10.0` and BenchmarkDotNet 0.15.8.

Source SHA-256 `3f0eb5c515b3fc69258ce7aa39cc86fdbae9491a1ba9fb9fe4524727c468a524`. Each case used 6–9 warmups and 18 actual iterations, retaining 15–18 samples. See `artifacts/runs/20261215T143049036Z-b6e7c268817d4221bd44743eb4b4aaba/` for the manifest, full JSON, Markdown report, native observations and checksums.

Time and allocation are per reported operation. Error is the BenchmarkDotNet confidence interval half-width. Ratio divides Mean by the baseline Mean for the same parameters. GC columns count collections per 1,000 operations.

### Filter to array

Operation unit is one array materialized.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | ForLoop (baseline) | 33.99 | 32.22 | 3.671 | 3.927 | 1 | 112 | 0.0088 | 0 | 0 | 18 |
| Size=16 | ForeachLoop | 44.83 | 42.37 | 9.355 | 10.01 | 1.319 | 112 | 0.008882 | 0 | 0 | 18 |
| Size=16 | Linq | 74.27 | 73.33 | 7.229 | 7.423 | 2.185 | 88 | 0.00699 | 0 | 0 | 17 |
| Size=4096 | ForLoop (baseline) | 3,712 | 3,781 | 397.3 | 408 | 1 | 12,544 | 0.99 | 0.01435 | 0 | 17 |
| Size=4096 | ForeachLoop | 4,205 | 4,104 | 548.4 | 563.2 | 1.133 | 12,544 | 0.9927 | 0.01324 | 0 | 17 |
| Size=4096 | Linq | 13,410 | 13,220 | 842.5 | 865.2 | 3.612 | 4,168 | 0.3055 | 0 | 0 | 17 |

### Project to array

Operation unit is one array materialized.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | ForLoop (baseline) | 17.41 | 17.42 | 1.462 | 1.367 | 1 | 88 | 0.006955 | 0 | 0 | 15 |
| Size=16 | ForeachLoop | 28.25 | 27.03 | 5.889 | 6.301 | 1.622 | 88 | 0.006967 | 0 | 0 | 18 |
| Size=16 | Linq | 146 | 147.3 | 21.61 | 22.19 | 8.384 | 136 | 0.01075 | 0 | 0 | 17 |
| Size=4096 | ForLoop (baseline) | 3,001 | 2,863 | 390 | 400.5 | 1 | 16,408 | 1.302 | 0 | 0 | 17 |
| Size=4096 | ForeachLoop | 4,862 | 4,185 | 1,283 | 1,373 | 1.62 | 16,408 | 1.304 | 0 | 0 | 18 |
| Size=4096 | Linq | 12,280 | 12,090 | 932.9 | 998.2 | 4.094 | 16,456 | 1.285 | 0 | 0 | 18 |

### Sum

Operation unit is one sequence summed.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | ForLoop (baseline) | 15.3 | 15.73 | 1.404 | 1.442 | 1 | 0 | 0 | 0 | 0 | 17 |
| Size=16 | ForeachLoop | 14.06 | 13.79 | 1.173 | 1.255 | 0.919 | 0 | 0 | 0 | 0 | 18 |
| Size=16 | Linq | 25.76 | 22.95 | 5.609 | 6.001 | 1.684 | 0 | 0 | 0 | 0 | 18 |
| Size=4096 | ForLoop (baseline) | 3,663 | 3,240 | 892.9 | 955.4 | 1 | 0 | 0 | 0 | 0 | 18 |
| Size=4096 | ForeachLoop | 3,064 | 2,988 | 322.2 | 330.9 | 0.8364 | 0 | 0 | 0 | 0 | 17 |
| Size=4096 | Linq | 2,987 | 2,949 | 509.9 | 523.6 | 0.8153 | 0 | 0 | 0 | 0 | 17 |

## Result interpretation

With 4,096 inputs, LINQ filtering and materialization took 13.41 µs and allocated 4,168 B. The `for` implementation took 3.712 µs and allocated 12,544 B. LINQ projection took 12.28 µs with 16,456 B, and loop projection took 3.001 µs with 16,408 B. In the separate scalar sum group, LINQ and `for` took 2.987 µs and 3.663 µs, respectively. These comparisons apply to the measured array source and selected terminal operations. BenchmarkDotNet flagged 6 cases for possible multimodality in this session.

Compare LINQ and loops inside each group. Iterator execution, delegate calls and materialization can contribute to the observed times. The known projection size lets both loops reserve exactly one output array.

## CPU and memory considerations

Filtering can allocate temporary storage as well as a result. Projection has an exact output length. The sum retains a scalar and the selector converts each input to `long`. Managed allocation and elapsed time describe these workloads under BenchmarkDotNet.

## Trade-offs

Direct loops provide explicit control of allocation and index use. LINQ composes operations and can optimize specific sources or terminal operations. The array source matters because `foreach` over an array has a different execution path from `foreach` over an `IEnumerable<int>`.

## Common mistakes

Timing a lazy query before consumption or comparing a scalar sum with an emitted array changes the operation.

## When to use

Use these groups to evaluate loops and LINQ over an array when the caller needs the same output.

## When not to use

Test independently when the source streams, the predicate is expensive, or the caller can stop early.
