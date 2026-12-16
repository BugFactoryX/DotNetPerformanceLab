# Dynamic PGO and receiver shape

## Problem statement

What changes when the runtime can instrument one interface call site with either one repeated receiver type or two alternating types?

## Implementations

Each item makes one call at the same non-inlined interface site. The monomorphic array contains one sealed type. The polymorphic array alternates between two sealed types that apply the same transform. PGO disabled is the baseline for each size and receiver shape. Both jobs enable tiering and disable ReadyToRun. [Implementation](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Runtime/DynamicPgoBenchmarks.cs)

## Benchmark methodology

One operation processes 16 or 256 items and returns the same 64-bit sum across all four combinations. The receiver array is built in setup. Independent untimed processes record instrumented code and the available optimized tiers. Guarded devirtualization and inlining claims are based on the observed disassembly for that receiver shape. [Correctness tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/RuntimeCompilationWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo runtime.dynamic-pgo
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run runtime.dynamic-pgo --profile standard
```

Restore and build the workspace in Release before running either command. The CLI reports the artifact directory. [Getting started](../../../GETTING_STARTED.md) · [Measurement guide](../../../MEASUREMENT.md) · [Benchmark catalog](../../../BENCHMARK_INDEX.md)

## Actual measured results

BenchmarkDotNet standard run `20261215T165208272Z-8791c57acf7543f18b2e85dbf0792d6a` completed at 2026-12-15 16:53:37 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, 11th Gen Intel(R) Core(TM) i7-11800H @ 2.30GHz, X64, 16 available logical processors, 15.49 GiB visible RAM, SDK 10.0.405 and .NET 10.0.16.

Source SHA-256 `a5190ba5e4bf2a6ef9fc210f48c251eef7ea4fde1ee92efd98674157752d5491`. The evidence bundle is `artifacts/runs/20261215T165208272Z-8791c57acf7543f18b2e85dbf0792d6a/`. It includes the manifest, normalized results, raw observations and SHA-256 checksums.

BenchmarkDotNet 0.15.8 recorded 6–9 warm-up and 13–18 actual iterations per case with 13–18 retained samples. The child reported X64, Vector<int> width 8, SSE2 True, AVX True, AVX2 True, AVX-512F True and AdvSimd False.

Times and allocations are per operation. Error is the confidence interval half-width. Ratio divides the mean by the matching baseline mean. The GC columns are collections per 1,000 operations. Item throughput is input size divided by the mean in seconds.

### Profiled interface call site

The operation is one **batch completed**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 / 1 / 2 | Items/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Polymorphic=false, Size=16 | PgoDisabled (baseline) | 30.61 | 30.53 | 0.6118 | 0.6282 | 1 | 0 | 0 / 0 / 0 | 522,800,000 | 17 |
| Polymorphic=false, Size=16 | PgoEnabled | 13.2 | 13.2 | 0.3673 | 0.3772 | 0.4314 | 0 | 0 / 0 / 0 | 1,212,000,000 | 17 |
| Polymorphic=true, Size=16 | PgoDisabled (baseline) | 31.53 | 31.37 | 0.9624 | 0.9452 | 1 | 0 | 0 / 0 / 0 | 507,400,000 | 16 |
| Polymorphic=true, Size=16 | PgoEnabled | 19.53 | 19.52 | 0.3989 | 0.3331 | 0.6193 | 0 | 0 / 0 / 0 | 819,400,000 | 13 |
| Polymorphic=false, Size=256 | PgoDisabled (baseline) | 425 | 424.4 | 10.74 | 10.55 | 1 | 0 | 0 / 0 / 0 | 602,400,000 | 16 |
| Polymorphic=false, Size=256 | PgoEnabled | 172.3 | 171 | 6.071 | 6.235 | 0.4054 | 0 | 0 / 0 / 0 | 1,486,000,000 | 17 |
| Polymorphic=true, Size=256 | PgoDisabled (baseline) | 535.7 | 519.5 | 34.97 | 37.41 | 1 | 0 | 0 / 0 / 0 | 477,900,000 | 18 |
| Polymorphic=true, Size=256 | PgoEnabled | 303.9 | 302.2 | 6.591 | 7.052 | 0.5673 | 0 | 0 / 0 / 0 | 842,400,000 | 18 |

The complete CLI invocation used 101.7 user CPU seconds and 4.843 system CPU seconds over 89.21 elapsed seconds. The invocation includes child processes and orchestration. The per-operation elapsed means use the timed boundaries above.

## Result interpretation

With 256 inputs, the monomorphic job averaged 425 ns with PGO disabled and 172.3 ns with PGO enabled. The polymorphic job averaged 535.7 ns and 303.9 ns, respectively. Enabled diagnostic launches observed monomorphic, instrumented tier present, synthesized profile recorded, an interface dispatch remained and polymorphic, instrumented tier present, synthesized profile recorded, an interface dispatch remained. The measurements compare the two configured runtime policies for this call site. BenchmarkDotNet flagged 1 cases with possible multimodality during this run.

## Trade-offs

An instrumented tier confirms that the PGO policy is active. The optimized JIT listing shows whether dynamic or synthesized profile information was used and whether an interface call remains. The elapsed time by itself establishes the cost of the observed run.

## Further reading

[CoreCLR instrumented tiers](https://github.com/dotnet/runtime/blob/main/docs/design/features/DynamicPgo-InstrumentedTiers.md)
