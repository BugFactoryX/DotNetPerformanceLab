# Tiered compilation steady state

## Problem statement

How does tiering affect a repeatedly invoked kernel once BenchmarkDotNet has warmed each job?

## Implementations

The two jobs call the same non-inlined integer mixing and reduction kernel. BenchmarkDotNet builds and launches dedicated Release processes with tiering disabled or enabled. The disabled job is the baseline. Both switch off ReadyToRun and Dynamic PGO. Quick JIT, Quick JIT for loops and on-stack replacement are explicitly configured for the enabled job. [Implementation](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Runtime/TieredCompilationBenchmarks.cs)

## Benchmark methodology

Each operation reads 16 or 256 deterministic integers and returns a 64-bit checksum. Input allocation is in global setup. Dry is a plumbing check. The standard profile has its own pilot, warm-up and actual measurement stages. Separate JIT diagnostic launches record compilation tiers. The first-use lesson measures first calls and a warm-up window in separate processes. [Correctness tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/RuntimeCompilationWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo runtime.tiered-compilation
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run runtime.tiered-compilation --profile standard
```

Restore and build the workspace in Release before running either command. The CLI reports the artifact directory. [Getting started](../../../GETTING_STARTED.md) · [Measurement guide](../../../MEASUREMENT.md) · [Benchmark catalog](../../../BENCHMARK_INDEX.md)

## Actual measured results

BenchmarkDotNet standard run `20261215T165110841Z-2d854ae91c714c3d98c47ef717c6256f` completed at 2026-12-15 16:52:08 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, 11th Gen Intel(R) Core(TM) i7-11800H @ 2.30GHz, X64, 16 available logical processors, 15.49 GiB visible RAM, SDK 10.0.405 and .NET 10.0.16.

Source SHA-256 `a5190ba5e4bf2a6ef9fc210f48c251eef7ea4fde1ee92efd98674157752d5491`. The evidence bundle is `artifacts/runs/20261215T165110841Z-2d854ae91c714c3d98c47ef717c6256f/`. It includes the manifest, normalized results, raw observations and SHA-256 checksums.

BenchmarkDotNet 0.15.8 recorded 7–9 warm-up and 18 actual iterations per case with 16–18 retained samples. The child reported X64, Vector<int> width 8, SSE2 True, AVX True, AVX2 True, AVX-512F True and AdvSimd False.

Times and allocations are per operation. Error is the confidence interval half-width. Ratio divides the mean by the matching baseline mean. The GC columns are collections per 1,000 operations. Item throughput is input size divided by the mean in seconds.

### Tiered kernel

The operation is one **batch completed**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 / 1 / 2 | Items/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | TieredDisabled (baseline) | 11.16 | 11.08 | 0.5702 | 0.56 | 1 | 0 | 0 / 0 / 0 | 1,433,000,000 | 16 |
| Size=16 | TieredEnabled | 11.62 | 11.55 | 0.3332 | 0.3422 | 1.041 | 0 | 0 / 0 / 0 | 1,377,000,000 | 17 |
| Size=256 | TieredDisabled (baseline) | 167.8 | 167.2 | 4.203 | 4.316 | 1 | 0 | 0 / 0 / 0 | 1,526,000,000 | 17 |
| Size=256 | TieredEnabled | 168.5 | 166.6 | 4.357 | 4.662 | 1.005 | 0 | 0 / 0 / 0 | 1,519,000,000 | 18 |

The complete CLI invocation used 67.42 user CPU seconds and 4.458 system CPU seconds over 57.3 elapsed seconds. The invocation includes child processes and orchestration. The per-operation elapsed means use the timed boundaries above.

## Result interpretation

At 256 inputs, the tiered-disabled and tiered-enabled jobs averaged 167.8 ns and 168.5 ns, respectively, with 0 and 0 B per completed batch. The separate JIT diagnostic confirmed full optimization in the disabled process and Tier 0 and Tier 1 in the enabled process. A separate exercise reports first-call costs. BenchmarkDotNet flagged 1 cases with possible multimodality during this run.

## Trade-offs

Tiering balances initial compilation work and later optimized code. A warm BenchmarkDotNet mean applies to the measured kernel and policy. Startup latency and cold first calls have separate evidence.

## Further reading

[CoreCLR tiering and OSR](https://github.com/dotnet/runtime/blob/main/docs/design/features/OsrDetailsAndDebugging.md)
