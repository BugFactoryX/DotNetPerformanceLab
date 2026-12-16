# Boxing and typed value processing

## Problem statement

Measure the costs of typed and reference-based dispatch when reducing a batch of struct values.

## Implementations

The direct value-type baseline passes `NumericSample` by value. The generic variant uses a struct-constrained generic consumer. The object variant converts the value to `object` and unboxes it in the consumer. The interface variant boxes the value to `INumericSample` and reads the interface property. Each path returns the same 64-bit sum. [Workload](../../../../src/DotNetPerformanceLab.Workloads/Memory/BoxingWorkload.cs) · [Benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Memory/BoxingBenchmarks.cs)

## Benchmark methodology

Each operation sums a complete batch of 16 or 512 readonly values generated as `17 * index - 31`. The input array is prepared once. Each path calls one `NoInlining` consumer per element. That symmetric call boundary keeps boxing and dispatch visible instead of benchmarking an inline cast immediately reversed by the JIT. The engine consumes the returned sum. The standard profile measures in a separate Release process and records managed allocation and GC counts through MemoryDiagnoser. [Equivalence tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/BoxingWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo memory.boxing
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run memory.boxing --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md). The CLI reports the artifact directory. See the [measurement guide](../../../MEASUREMENT.md) for the run profiles.

## Actual measured results

BenchmarkDotNet standard run `20261215T144454647Z-8df6c392518e479393d809913190acac` ran on 2026-12-15 14:44:54–14:47:01 UTC. Environment was Ubuntu 24.04.5 LTS in Docker on WSL2, an Intel Core i7-11800H, 15.49 GiB visible RAM, SDK 10.0.405, runtime .NET 10.0.16, Release `net10.0` and BenchmarkDotNet 0.15.8.

Source SHA-256 `3f0eb5c515b3fc69258ce7aa39cc86fdbae9491a1ba9fb9fe4524727c468a524`. Each case used 7–9 warmups and 18 actual iterations, retaining 16–18 samples. See `artifacts/runs/20261215T144454647Z-8df6c392518e479393d809913190acac/` for the manifest, full JSON, Markdown report, native observations and checksums.

Time and allocation are per reported operation. Error is the BenchmarkDotNet confidence interval half-width. Ratio divides Mean by the baseline Mean for the same parameters. GC columns count collections per 1,000 operations.

### Boxing paths

The reported unit is **batch summed**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | ValueType (baseline) | 17.71 | 17.64 | 0.8899 | 0.9138 | 1 | 0 | 0 | 0 | 0 | 17 |
| Size=16 | ConstrainedGeneric | 34.77 | 31.88 | 8.339 | 8.922 | 1.963 | 0 | 0 | 0 | 0 | 18 |
| Size=16 | BoxAndUnbox | 241.6 | 254.8 | 70.79 | 75.74 | 13.64 | 384 | 0.03036 | 0 | 0 | 18 |
| Size=16 | BoxToInterface | 233.3 | 247.6 | 50.42 | 53.95 | 13.17 | 384 | 0.03013 | 0 | 0 | 18 |
| Size=512 | ValueType (baseline) | 1,002 | 947.9 | 180.7 | 193.3 | 1 | 0 | 0 | 0 | 0 | 18 |
| Size=512 | ConstrainedGeneric | 1,758 | 1,816 | 431.1 | 461.3 | 1.755 | 0 | 0 | 0 | 0 | 18 |
| Size=512 | BoxAndUnbox | 6,528 | 6,465 | 1,089 | 1,118 | 6.517 | 12,288 | 0.9612 | 0 | 0 | 17 |
| Size=512 | BoxToInterface | 5,560 | 5,287 | 841.8 | 826.7 | 5.55 | 12,288 | 0.9565 | 0 | 0 | 16 |

## Result interpretation

For a batch of 512 values, the value and generic paths took 1.002 µs and 1.758 µs with 0 B per batch in both cases. Boxing through object and through the interface took 6.528 µs and 5.56 µs. Both allocated 12,288 B per batch, or 24 B per input value at this setting. BenchmarkDotNet flagged two cases for possible multimodality in this session.

Boxing variants are expected to allocate reference objects. Compare measured allocations and elapsed time because the JIT can optimize dispatch and code sharing differently across contracts.

## CPU and memory considerations

`BoxAndUnbox` pays for conversion through an object reference, and `BoxToInterface` uses a boxed interface receiver. The constrained generic variant retains a value-type path. Values are read-only and the timed methods all accumulate the same data. [Boxing and unboxing](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/types/boxing-and-unboxing)

## Trade-offs

A strongly typed contract can preserve value representation. Object and interface boundaries support heterogeneous callers, where their convenience can outweigh conversion costs.

## Common mistakes

Avoid boxing in setup when the desired cost is boxing per call. Symmetric call boundaries matter when comparing a cast that the JIT can eliminate with dispatch that must remain.

## When to use

Prefer a typed or appropriately constrained generic API when hot paths repeatedly process structs.

## When not to use

Treat measurements from these small structs as workload-specific when working with large structs, heterogeneous data or an API that requires a reference type.
