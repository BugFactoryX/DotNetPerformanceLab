# First JIT use and warming

## Problem statement

How much elapsed time is spent on the first invocation of a managed kernel, and how does that change after active warm-up?

## Implementations

Each observation uses a new Release process. The first call goes through a non-inlined target for the first time, after the input and counters are ready. The same child processes the same data in an active quarter-second warm-up window and measures a fixed post-warm-up batch. Tiered-disabled is the baseline. Both modes disable ReadyToRun and PGO. [Implementation](../../../../benchmarks/DotNetPerformanceLab.RuntimeProbe/ProbeRun.cs)

## Benchmark methodology

The first interval starts inside the child, immediately before the target, and ends as it returns. It includes first-call compilation and useful work. Process creation and input construction occur before this interval. Warm-up counts measure work completed in a time window. The final rows use nanoseconds per completed kernel call. The standard profile measures 12 new processes per configuration and size. [Correctness tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/RuntimeCompilationWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo runtime.jit-first-use
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run runtime.jit-first-use --profile standard
```

Restore and build the workspace in Release before running either command. The CLI reports the artifact directory. [Getting started](../../../GETTING_STARTED.md) · [Measurement guide](../../../MEASUREMENT.md) · [Benchmark catalog](../../../BENCHMARK_INDEX.md)

## Actual measured results

Standalone process standard run `20261215T165049691Z-8cbe05e4138f4e55a1fd91c468fa3dc7` completed at 2026-12-15 16:51:10 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, 11th Gen Intel(R) Core(TM) i7-11800H @ 2.30GHz, X64, 16 available logical processors, 15.49 GiB visible RAM, SDK 10.0.405 and .NET 10.0.16.

Source SHA-256 `a5190ba5e4bf2a6ef9fc210f48c251eef7ea4fde1ee92efd98674157752d5491`. The evidence bundle is `artifacts/runs/20261215T165049691Z-8cbe05e4138f4e55a1fd91c468fa3dc7/`. It includes the manifest, normalized results, raw observations and SHA-256 checksums.

Elapsed times are per declared operation. Each sample represents an independent child launch. A dash marks an unavailable observation. GC columns are collections per 1,000 operations.

The warm-up rows time a whole active window. The post-warm-up rows are per kernel call. The number of warm-up calls varies with elapsed time and scheduling.

### First invocation

The operation is one **batch completed**.

| Parameters | Variant | Mean elapsed | Median elapsed | StdDev | Ratio | B/op | Gen 0 / 1 / 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | TieredDisabled (baseline) | 162 µs | 154.5 µs | 21.02 µs | 1 | 0 | 0 / 0 / 0 | 12 |
| Size=16 | TieredEnabled | 132.2 µs | 130.1 µs | 10.89 µs | 0.8164 | 0 | 0 / 0 / 0 | 12 |
| Size=256 | TieredDisabled (baseline) | 154.9 µs | 152.2 µs | 13.33 µs | 1 | 0 | 0 / 0 / 0 | 12 |
| Size=256 | TieredEnabled | 142.4 µs | 130.8 µs | 28.82 µs | 0.9198 | 0 | 0 / 0 / 0 | 12 |

### Active warm-up

The operation is one **warm-up window**.

| Parameters | Variant | Mean elapsed | Median elapsed | StdDev | Ratio | B/op | Gen 0 / 1 / 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | TieredDisabled (baseline) | 250 ms | 250 ms | 1.69 µs | 1 | 0 | 0 / 0 / 0 | 12 |
| Size=16 | TieredEnabled | 250 ms | 250 ms | 2.103 µs | 1 | 0 | 0 / 0 / 0 | 12 |
| Size=256 | TieredDisabled (baseline) | 250.1 ms | 250.1 ms | 26.61 µs | 1 | 0 | 0 / 0 / 0 | 12 |
| Size=256 | TieredEnabled | 250.2 ms | 250.2 ms | 49.84 µs | 1.001 | 0 | 0 / 0 / 0 | 12 |

### Post-warm-up kernel

The operation is one **batch completed**.

| Parameters | Variant | Mean elapsed | Median elapsed | StdDev | Ratio | B/op | Gen 0 / 1 / 2 | Items/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | TieredDisabled (baseline) | 12.06 ns | 11.02 ns | 2.57 ns | 1 | 0 | 0 / 0 / 0 | 1,326,000,000 | 12 |
| Size=16 | TieredEnabled | 11.4 ns | 10.55 ns | 2.174 ns | 0.9448 | 0 | 0 / 0 / 0 | 1,404,000,000 | 12 |
| Size=256 | TieredDisabled (baseline) | 166.1 ns | 165.8 ns | 3.939 ns | 1 | 0 | 0 / 0 / 0 | 1,541,000,000 | 12 |
| Size=256 | TieredEnabled | 166.4 ns | 164.7 ns | 6.126 ns | 1.002 | 0 | 0 / 0 / 0 | 1,538,000,000 | 12 |

The complete CLI invocation used 22 user CPU seconds and 1.183 system CPU seconds over 21.1 elapsed seconds. The invocation includes child processes and orchestration. The per-operation elapsed means use the timed boundaries above.

## Result interpretation

At 256 inputs, the first invocation averaged 154.9 µs with tiering disabled and 142.4 µs with tiering enabled. The distinct post-warm-up means were 166.1 ns and 166.4 ns. The warm-up windows completed 776,704–23,023,616 calls across both sizes and modes. The fixed window characterizes how much work ran before the post-warm-up interval.

## Trade-offs

A first call is useful for understanding latency-sensitive code paths. The subsequent phases show how the same workload behaves when calls are repeated. The separate steady-state lesson uses BenchmarkDotNet.

## Further reading

[Runtime compilation options](https://learn.microsoft.com/en-us/dotnet/core/runtime-config/compilation)
