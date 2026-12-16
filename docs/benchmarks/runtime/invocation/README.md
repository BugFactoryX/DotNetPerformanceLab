# Reflection, delegates and compiled expressions

## Problem statement

Distinguish method discovery, delegate creation and the recurring cost of calling a previously selected method.

## Implementations

Discovery compares name-only lookup with signature-qualified lookup for the same unambiguous method. Creation compares `MethodInfo.CreateDelegate<Func<int, int>>()` with an expression tree calling the same method. The steady-state group uses a direct static call as baseline, reflection with per-call lookup, cached reflection, a cached delegate and a cached compiled expression. [Workload](../../../../src/DotNetPerformanceLab.Workloads/Runtime/InvocationWorkload.cs) · [Benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Runtime/InvocationBatchBenchmarks.cs)

## Benchmark methodology

Discovery and creation each use two target methods, `Mix` and `Offset`. Discovery returns method metadata and may hit runtime metadata caches. Both creation variants start from a cached `MethodInfo` and return a callable delegate. Invocation sums results from 16 or 256 deterministic integers using `Mix`; setup resolves the cached method and creates both delegates. Reflection paths both allocate an argument array and box the integer argument and result. The target method is kept out of line for every invocation variant. The standard profile measures in a separate Release process and records managed allocation and GC counts through MemoryDiagnoser. [Equivalence tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/InvocationWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo runtime.invocation
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run runtime.invocation --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md). The CLI reports the artifact directory. See the [measurement guide](../../../MEASUREMENT.md) for the run profiles.

## Actual measured results

BenchmarkDotNet standard run `20261215T144701983Z-4903afcb774647788b167c27a078dc86` ran on 2026-12-15 14:47:01–14:54:40 UTC. Environment was Ubuntu 24.04.5 LTS in Docker on WSL2, an Intel Core i7-11800H, 15.49 GiB visible RAM, SDK 10.0.405, runtime .NET 10.0.16, Release `net10.0` and BenchmarkDotNet 0.15.8.

Source SHA-256 `3f0eb5c515b3fc69258ce7aa39cc86fdbae9491a1ba9fb9fe4524727c468a524`. Each case used 6–9 warmups and 18 actual iterations, retaining 15–18 samples. See `artifacts/runs/20261215T144701983Z-4903afcb774647788b167c27a078dc86/` for the manifest, full JSON, Markdown report, native observations and checksums.

Time and allocation are per reported operation. Error is the BenchmarkDotNet confidence interval half-width. Ratio divides Mean by the baseline Mean for the same parameters. GC columns count collections per 1,000 operations.

### Method discovery

The reported unit is **method resolved**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| MethodName=Mix | ByName (baseline) | 42.7 | 42.17 | 9.207 | 9.851 | 1 | 0 | 0 | 0 | 0 | 18 |
| MethodName=Mix | BySignature | 422.2 | 423 | 56.49 | 55.48 | 9.888 | 96 | 0.007477 | 0 | 0 | 16 |
| MethodName=Offset | ByName (baseline) | 33.34 | 33.8 | 3.343 | 3.127 | 1 | 0 | 0 | 0 | 0 | 15 |
| MethodName=Offset | BySignature | 382.6 | 388.6 | 49.05 | 45.88 | 11.48 | 96 | 0.00751 | 0 | 0 | 15 |

### Delegate creation

The reported unit is **delegate created**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| MethodName=Mix | CreateDelegate (baseline) | 1,133 | 1,144 | 175.3 | 180.1 | 1 | 64 | 0.002626 | 0 | 0 | 17 |
| MethodName=Mix | CompileExpression | 145,800 | 165,000 | 34,970 | 35,910 | 128.7 | 4,616 | 0 | 0 | 0 | 17 |
| MethodName=Offset | CreateDelegate (baseline) | 1,202 | 1,273 | 181 | 177.7 | 1 | 64 | 0.003946 | 0 | 0 | 16 |
| MethodName=Offset | CompileExpression | 121,400 | 118,900 | 20,740 | 21,300 | 101 | 4,616 | 0 | 0 | 0 | 17 |

### Invocation batch

The reported unit is **batch invoked**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | Direct (baseline) | 69.05 | 62.52 | 20.81 | 20.44 | 1 | 0 | 0 | 0 | 0 | 16 |
| Size=16 | ReflectionWithLookup | 2,310 | 2,149 | 445.8 | 437.9 | 33.46 | 1,280 | 0.09638 | 0 | 0 | 16 |
| Size=16 | CachedReflection | 1,655 | 1,671 | 250.9 | 234.7 | 23.96 | 1,280 | 0.1014 | 0 | 0 | 15 |
| Size=16 | Delegate | 113.5 | 123.3 | 25.02 | 26.78 | 1.643 | 0 | 0 | 0 | 0 | 18 |
| Size=16 | CompiledExpression | 70.99 | 69.49 | 11.64 | 12.45 | 1.028 | 0 | 0 | 0 | 0 | 18 |
| Size=256 | Direct (baseline) | 988.1 | 964.6 | 89.79 | 96.08 | 1 | 0 | 0 | 0 | 0 | 18 |
| Size=256 | ReflectionWithLookup | 37,300 | 35,500 | 6,676 | 6,557 | 37.74 | 20,480 | 1.41 | 0 | 0 | 16 |
| Size=256 | CachedReflection | 19,940 | 20,170 | 1,962 | 2,100 | 20.18 | 20,480 | 1.603 | 0 | 0 | 18 |
| Size=256 | Delegate | 1,301 | 1,322 | 105 | 103.2 | 1.316 | 0 | 0 | 0 | 0 | 16 |
| Size=256 | CompiledExpression | 1,098 | 1,074 | 109.1 | 112 | 1.111 | 0 | 0 | 0 | 0 | 17 |

## Result interpretation

In the batch of 256 calls, the direct, per-call lookup, cached reflection, delegate and compiled expression means were 988.1 ns, 37.3 µs, 19.94 µs, 1.301 µs and 1.098 µs, respectively. Cached reflection allocated 20,480 B per batch, and the typed delegate allocated 0 B. For `Mix`, binding a delegate from cached metadata took 1.133 µs, and building and compiling its expression took 145.8 µs. The creation means are per delegate. BenchmarkDotNet issued 2 minimum-iteration-time warnings. BenchmarkDotNet flagged 8 cases for possible multimodality in this session.

Discovery and code generation trade initial work for flexibility. Typed delegates avoid the reflection argument boundary in steady state. Compare means only within each operation group.

## CPU and memory considerations

Construction of the expression and its compilation are timed together. The reflection cases retain the same invocation shape, which makes the effect of performing the lookup per call visible. [Executing expression trees](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/expression-trees/expression-trees-execution)

## Trade-offs

A direct call suits a fixed target. Cached typed delegates can serve repeated calls to a dynamically selected compatible method. Compiled expressions are useful when the real invocation needs adaptation or composition.

## Common mistakes

Treating repeated metadata lookup as a fresh-process startup metric or including compilation in only one steady-state path changes the question.

## When to use

Use cached metadata or a cached typed delegate when dynamic discovery is needed and the same operation runs many times.

## When not to use

Keep one-off discovery and execution costs visible for rare or short-lived operations. Check dynamic-code support and trimming requirements when targeting native AOT.
