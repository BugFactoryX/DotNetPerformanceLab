# Method dispatch and inlining

## Problem statement

How do the call target and inline policy affect an otherwise equivalent reduction?

## Implementations

The direct sealed receiver is the dispatch baseline. Static, virtual, interface and struct-constrained generic variants call the same integer transform. The inlining group compares an aggressive hint with a no-inline callee. Each measured loop has an explicit non-inline outer boundary, with the callee and its binding isolated inside the loop. [Implementation](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Runtime/MethodDispatchBenchmarks.cs)

## Benchmark methodology

Each operation sums 16 or 256 deterministic item results. The jobs disable tiering and ReadyToRun so the benchmark and its separate JIT diagnostic use a fully optimized JIT configuration. The benchmark records elapsed time and managed allocation. The diagnostic shows the machine instructions and call sites emitted for the same workload. [Correctness tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/RuntimeCompilationWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo runtime.method-dispatch
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run runtime.method-dispatch --profile standard
```

Restore and build the workspace in Release before running either command. The CLI reports the artifact directory. [Getting started](../../../GETTING_STARTED.md) · [Measurement guide](../../../MEASUREMENT.md) · [Benchmark catalog](../../../BENCHMARK_INDEX.md)

## Actual measured results

BenchmarkDotNet standard run `20261215T165544284Z-6f2fc71c696d459e8cc81a642d1a26d1` completed at 2026-12-15 16:58:10 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, 11th Gen Intel(R) Core(TM) i7-11800H @ 2.30GHz, X64, 16 available logical processors, 15.49 GiB visible RAM, SDK 10.0.405 and .NET 10.0.16.

Source SHA-256 `a5190ba5e4bf2a6ef9fc210f48c251eef7ea4fde1ee92efd98674157752d5491`. The evidence bundle is `artifacts/runs/20261215T165544284Z-6f2fc71c696d459e8cc81a642d1a26d1/`. It includes the manifest, normalized results, raw observations and SHA-256 checksums.

BenchmarkDotNet 0.15.8 recorded 6–9 warm-up and 12–18 actual iterations per case with 11–18 retained samples. The child reported X64, Vector<int> width 8, SSE2 True, AVX True, AVX2 True, AVX-512F True and AdvSimd False.

Times and allocations are per operation. Error is the confidence interval half-width. Ratio divides the mean by the matching baseline mean. The GC columns are collections per 1,000 operations. Item throughput is input size divided by the mean in seconds.

### Dispatch paths

The operation is one **batch completed**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 / 1 / 2 | Items/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | Direct (baseline) | 9.676 | 9.656 | 0.3367 | 0.3603 | 1 | 0 | 0 / 0 / 0 | 1,654,000,000 | 18 |
| Size=16 | Static | 8.646 | 8.565 | 0.3247 | 0.3474 | 0.8935 | 0 | 0 / 0 / 0 | 1,851,000,000 | 18 |
| Size=16 | Virtual | 18.64 | 18.6 | 1.321 | 1.297 | 1.926 | 0 | 0 / 0 / 0 | 858,400,000 | 16 |
| Size=16 | Interface | 22.98 | 22.93 | 0.4661 | 0.337 | 2.375 | 0 | 0 / 0 / 0 | 696,400,000 | 11 |
| Size=16 | Generic | 8.798 | 8.759 | 0.3359 | 0.3594 | 0.9092 | 0 | 0 / 0 / 0 | 1,819,000,000 | 18 |
| Size=256 | Direct (baseline) | 147.5 | 147.7 | 1.817 | 1.418 | 1 | 0 | 0 / 0 / 0 | 1,736,000,000 | 12 |
| Size=256 | Static | 143.3 | 141.8 | 3.105 | 3.322 | 0.9716 | 0 | 0 / 0 / 0 | 1,786,000,000 | 18 |
| Size=256 | Virtual | 249.6 | 249.4 | 6.175 | 6.341 | 1.692 | 0 | 0 / 0 / 0 | 1,026,000,000 | 17 |
| Size=256 | Interface | 359.5 | 358.8 | 6.875 | 5.368 | 2.437 | 0 | 0 / 0 / 0 | 712,100,000 | 12 |
| Size=256 | Generic | 142.8 | 142.7 | 2.585 | 2.018 | 0.968 | 0 | 0 / 0 / 0 | 1,793,000,000 | 12 |

### Inlining hints

The operation is one **batch completed**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 / 1 / 2 | Items/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | NoInlining (baseline) | 18.32 | 17.87 | 1.182 | 1.214 | 1 | 0 | 0 / 0 / 0 | 873,500,000 | 17 |
| Size=16 | AggressiveInlining | 8.336 | 8.23 | 0.2745 | 0.2819 | 0.4551 | 0 | 0 / 0 / 0 | 1,919,000,000 | 17 |
| Size=256 | NoInlining (baseline) | 251.8 | 249.7 | 8.904 | 9.144 | 1 | 0 | 0 / 0 / 0 | 1,017,000,000 | 17 |
| Size=256 | AggressiveInlining | 151.9 | 150.8 | 6.645 | 6.824 | 0.6032 | 0 | 0 / 0 / 0 | 1,685,000,000 | 17 |

The complete CLI invocation used 162.9 user CPU seconds and 6.104 system CPU seconds over 145.8 elapsed seconds. The invocation includes child processes and orchestration. The per-operation elapsed means use the timed boundaries above.

## Result interpretation

For 256 inputs, the dispatch means were `Direct` 147.5 ns, `Static` 143.3 ns, `Virtual` 249.6 ns, `Interface` 359.5 ns, `Generic` 142.8 ns. The no-inline and aggressive-inline variants measured 251.8 ns and 151.9 ns. The separate optimized JIT listing contains a call to the no-inline callee and omits a call instruction to the aggressively inlined callee. BenchmarkDotNet flagged 4 cases with possible multimodality during this run.

## Trade-offs

A call kind creates opportunities for specialization or devirtualization. The aggressive hint is advisory. Compare the observed instructions with measured time, especially when a callee is small enough for its body to merge into the loop.

## Further reading

[CoreCLR JIT disassembly](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/jit/viewing-jit-dumps.md)
