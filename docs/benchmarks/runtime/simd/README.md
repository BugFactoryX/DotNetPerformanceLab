# Scalar and SIMD aggregation

## Problem statement

What is the effect of using the runtime's hardware-accelerated vector widths for exact signed integer aggregation?

## Implementations

The scalar baseline and the three vector implementations sum signed Int32 inputs into an Int64 result. Vector implementations widen each lane before accumulating and consume any trailing elements with the same scalar loop. The target checks `Vector.IsHardwareAccelerated` and the fixed-width capabilities. The x86 integer Vector256 path requires AVX2. Unsupported variants are omitted from timing and reported explicitly. [Implementation](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Runtime/VectorAggregationBenchmarks.cs)

## Benchmark methodology

Each operation sums an array of 16, 1,031 or 32,771 deterministic integers. The latter two sizes exercise scalar tails. BenchmarkDotNet records time, managed allocation and GC counts. A separate untimed-to-BenchmarkDotNet process experiment reports CPU time over fixed repeated sums at the largest size. ISA flags and vector width are recorded by the runtime. [Correctness tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/VectorAggregationWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo runtime.simd
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run runtime.simd --profile standard
```

Restore and build the workspace in Release before running either command. The CLI reports the artifact directory. [Getting started](../../../GETTING_STARTED.md) · [Measurement guide](../../../MEASUREMENT.md) · [Benchmark catalog](../../../BENCHMARK_INDEX.md)

## Actual measured results

BenchmarkDotNet standard run `20261215T165337677Z-43c8f683b06d4172bbc20aec565c74cf` completed at 2026-12-15 16:55:43 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, 11th Gen Intel(R) Core(TM) i7-11800H @ 2.30GHz, X64, 16 available logical processors, 15.49 GiB visible RAM, SDK 10.0.405 and .NET 10.0.16.

Source SHA-256 `a5190ba5e4bf2a6ef9fc210f48c251eef7ea4fde1ee92efd98674157752d5491`. The evidence bundle is `artifacts/runs/20261215T165337677Z-43c8f683b06d4172bbc20aec565c74cf/`. It includes the manifest, normalized results, raw observations and SHA-256 checksums.

BenchmarkDotNet 0.15.8 recorded 6–9 warm-up and 12–18 actual iterations per case with 11–18 retained samples. The child reported X64, Vector<int> width 8, SSE2 True, AVX True, AVX2 True, AVX-512F True and AdvSimd False.

Times and allocations are per operation. Error is the confidence interval half-width. Ratio divides the mean by the matching baseline mean. The GC columns are collections per 1,000 operations. Item throughput is input size divided by the mean in seconds.

### Vector sum

The operation is one **array summed**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 / 1 / 2 | Items/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | Scalar (baseline) | 5.672 | 5.669 | 0.216 | 0.2311 | 1 | 0 | 0 / 0 / 0 | 2,821,000,000 | 18 |
| Size=16 | NumericsVector | 2.751 | 2.763 | 0.08347 | 0.08572 | 0.4851 | 0 | 0 / 0 / 0 | 5,816,000,000 | 17 |
| Size=16 | Intrinsic128 | 2.751 | 2.736 | 0.1477 | 0.145 | 0.4851 | 0 | 0 / 0 / 0 | 5,815,000,000 | 16 |
| Size=16 | Intrinsic256 | 1.941 | 1.931 | 0.07553 | 0.07757 | 0.3423 | 0 | 0 / 0 / 0 | 8,242,000,000 | 17 |
| Size=1031 | Scalar (baseline) | 316.7 | 317.4 | 4.803 | 3.473 | 1 | 0 | 0 / 0 / 0 | 3,256,000,000 | 11 |
| Size=1031 | NumericsVector | 122.5 | 121.9 | 2.446 | 2.042 | 0.3868 | 0 | 0 / 0 / 0 | 8,417,000,000 | 13 |
| Size=1031 | Intrinsic128 | 161.1 | 161.6 | 2.542 | 1.838 | 0.5086 | 0 | 0 / 0 / 0 | 6,402,000,000 | 11 |
| Size=1031 | Intrinsic256 | 98.32 | 98.71 | 3.23 | 3.456 | 0.3105 | 0 | 0 / 0 / 0 | 10,490,000,000 | 18 |
| Size=32771 | Scalar (baseline) | 10,170 | 10,090 | 265.9 | 284.5 | 1 | 0 | 0 / 0 / 0 | 3,224,000,000 | 18 |
| Size=32771 | NumericsVector | 3,769 | 3,753 | 92.43 | 94.92 | 0.3707 | 0 | 0 / 0 / 0 | 8,696,000,000 | 17 |
| Size=32771 | Intrinsic128 | 4,932 | 4,907 | 90.32 | 65.3 | 0.4852 | 0 | 0 / 0 / 0 | 6,644,000,000 | 11 |
| Size=32771 | Intrinsic256 | 3,348 | 2,957 | 669 | 715.8 | 0.3294 | 0 | 0 / 0 / 0 | 9,788,000,000 | 18 |

### Separate CPU experiment

| Variant | Status | Elapsed time | Process CPU |
| --- | --- | ---: | ---: |
| Scalar | PASS | 410.8 ms | 411.6 ms |
| NumericsVector | PASS | 277.8 ms | 280.2 ms |
| Intrinsic128 | PASS | 280.1 ms | 281.6 ms |
| Intrinsic256 | PASS | 251.4 ms | 252.9 ms |

The complete CLI invocation used 139.4 user CPU seconds and 5.068 system CPU seconds over 126.3 elapsed seconds. The invocation includes child processes and orchestration. The per-operation elapsed means use the timed boundaries above.

## Result interpretation

For 32,771 elements, the measured means were `Scalar` 10.17 µs, `NumericsVector` 3.769 µs, `Intrinsic128` 4.932 µs, `Intrinsic256` 3.348 µs. Each implementation returned the same Int64 aggregate. The separate fixed-work process experiment reported CPU time over 32,768 calls per supported variant.

## Trade-offs

Widening protects the exact reduction across the entire Int32 range. Memory traffic, input size and the runtime-selected width affect throughput. The scalar implementation supports hosts with vector acceleration disabled.

## Further reading

[Vector256 acceleration](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.intrinsics.vector256.ishardwareaccelerated)
