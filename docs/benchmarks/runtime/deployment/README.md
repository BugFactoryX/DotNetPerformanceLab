# JIT, ReadyToRun and Native AOT deployment

## Problem statement

How do JIT, ReadyToRun and Native AOT deployment change process readiness, delivered size, memory use and warmed throughput?

## Implementations

The small runtime probe performs the same kernel and signals readiness with its checksum. It is published as framework-dependent JIT, self-contained JIT, self-contained ReadyToRun and Native AOT. Self-contained JIT is the comparison baseline when available. ReadyToRun is verified by the managed native header. Native AOT is verified by its native app and disabled dynamic-code capabilities. [Implementation](../../../../benchmarks/DotNetPerformanceLab.RuntimeProbe/ProbeRun.cs)

## Benchmark methodology

One sample starts a fresh process and ends at receipt of its readiness marker. The first launch after publishing and checking the managed PE headers is recorded separately from subsequent fresh launches. The file cache is left in its normal post-publication state, and whole-file digests are computed after the timed launches. The parent records working set and CPU at readiness. The managed variants run with tiering and PGO disabled and with ReadyToRun permitted. Every process separately times the already-warmed kernel. The output files, their sizes, checksums and PASS, FAIL or NOT SUPPORTED outcomes are retained alongside the timings. [Correctness tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/RuntimeCompilationWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo runtime.deployment
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run runtime.deployment --profile standard
```

Restore and build the workspace in Release before running either command. The CLI reports the artifact directory. [Getting started](../../../GETTING_STARTED.md) · [Measurement guide](../../../MEASUREMENT.md) · [Benchmark catalog](../../../BENCHMARK_INDEX.md)

## Actual measured results

Standalone process standard run `20261215T165810325Z-f187f7ca2404425fa68d363fb7b00a05` completed at 2026-12-15 16:59:04 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, 11th Gen Intel(R) Core(TM) i7-11800H @ 2.30GHz, X64, 16 available logical processors, 15.49 GiB visible RAM, SDK 10.0.405 and .NET 10.0.16.

Source SHA-256 `a5190ba5e4bf2a6ef9fc210f48c251eef7ea4fde1ee92efd98674157752d5491`. The evidence bundle is `artifacts/runs/20261215T165810325Z-f187f7ca2404425fa68d363fb7b00a05/`. It includes the manifest, normalized results, raw observations and SHA-256 checksums.

Elapsed times are per declared operation. Each sample represents an independent child launch. A dash marks an unavailable observation. GC columns are collections per 1,000 operations.

The process readiness rows time the launcher-to-marker interval. The warmed kernel rows are per kernel call.

### First process launch

The operation is one **process readiness**.

| Parameters | Variant | Mean elapsed | Median elapsed | StdDev | Ratio | B/op | Gen 0 / 1 / 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=256 | SelfContainedJit (baseline) | 27.57 ms | 27.57 ms | — | 1 | — | — / — / — | 1 |
| Size=256 | FrameworkJit | 28.68 ms | 28.68 ms | — | 1.041 | — | — / — / — | 1 |
| Size=256 | ReadyToRun | 24.15 ms | 24.15 ms | — | 0.8759 | — | — / — / — | 1 |
| Size=256 | NativeAot | 3.997 ms | 3.997 ms | — | 0.145 | — | — / — / — | 1 |

### Repeated process launch

The operation is one **process readiness**.

| Parameters | Variant | Mean elapsed | Median elapsed | StdDev | Ratio | B/op | Gen 0 / 1 / 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=256 | SelfContainedJit (baseline) | 41.31 ms | 40.84 ms | 9.946 ms | 1 | — | — / — / — | 10 |
| Size=256 | FrameworkJit | 43.93 ms | 43.12 ms | 13.53 ms | 1.064 | — | — / — / — | 10 |
| Size=256 | ReadyToRun | 33.54 ms | 31.01 ms | 7.934 ms | 0.812 | — | — / — / — | 10 |
| Size=256 | NativeAot | 4.391 ms | 3.942 ms | 1.316 ms | 0.1063 | — | — / — / — | 10 |

### Published steady state

The operation is one **batch completed**.

| Parameters | Variant | Mean elapsed | Median elapsed | StdDev | Ratio | B/op | Gen 0 / 1 / 2 | Items/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=256 | SelfContainedJit (baseline) | 199.8 ns | 204.1 ns | 17.57 ns | 1 | 0 | 0 / 0 / 0 | 1,281,000,000 | 11 |
| Size=256 | FrameworkJit | 256.6 ns | 260.1 ns | 61.39 ns | 1.284 | 0 | 0 / 0 / 0 | 997,500,000 | 11 |
| Size=256 | ReadyToRun | 196.7 ns | 194.2 ns | 22.72 ns | 0.9844 | 0 | 0 / 0 / 0 | 1,301,000,000 | 11 |
| Size=256 | NativeAot | 251.7 ns | 230.9 ns | 74.33 ns | 1.259 | 0 | 0 / 0 / 0 | 1,017,000,000 | 11 |

### Publication and process resources

| Variant | Status | Published files | Total bytes | Symbol bytes | Repeat-launch median working set (MiB) | Repeat-launch mean CPU (ms) | Warm kernel CPU ns/call |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| FrameworkJit | PASS | 7 | 180,721 | 39,684 | 31.9 | 34 | 304.1 |
| SelfContainedJit | PASS | 194 | 82,781,616 | 39,700 | 32.21 | 29 | 248.4 |
| ReadyToRun | PASS | 194 | 82,854,308 | 39,688 | 30.68 | 22 | 199.8 |
| NativeAot | PASS | 3 | 4,958,764 | 3,147,820 | 8.621 | 0 | 252.2 |

A zero in the repeat-launch CPU column means the process CPU counter had yet to advance at the observed sampling resolution.

The complete CLI invocation used 40.77 user CPU seconds and 6.866 system CPU seconds over 53.84 elapsed seconds. The invocation includes child processes and orchestration. The per-operation elapsed means use the timed boundaries above.

## Result interpretation

The linux-x64 builds used runtime 10.0.16. The first-launch samples were single observations. The repeated fresh launches averaged `FrameworkJit` 43.93 ms, `SelfContainedJit` 41.31 ms, `ReadyToRun` 33.54 ms, `NativeAot` 4.391 ms. Warmed kernel costs use the same checksum and inputs for all publications. The framework-dependent directory size excludes the installed shared runtime.

## Trade-offs

Framework-dependent deployment uses the shared runtime. Self-contained JIT and ReadyToRun carry runtime files. ReadyToRun targets a specific RID and still carries IL. Native AOT builds a RID-specific executable with trimming restrictions on reflection, dynamic code generation and dynamic assembly loading. The Linux native toolchain uses Clang and zlib development files. Windows requires the supported Visual C++ toolchain. The fixture uses explicit entry points and no reflection-driven serialization.

## Further reading

[Native AOT deployment requirements](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/) · [ReadyToRun compilation](https://learn.microsoft.com/en-us/dotnet/core/deploying/ready-to-run)
