# Heap arrays, spans and stack scratch buffers

## Problem statement

Compare short-lived scratch storage for a deterministic integer fill and sum.

## Implementations

The baseline allocates and indexes an `int[]`. The heap-span variant uses the same heap storage via `Span<int>`. The stack-span variant allocates a bounded span with `stackalloc`. All three fill every element with `(index * 3) ^ length` and accumulate the 64-bit sum. [Workload](../../../../src/DotNetPerformanceLab.Workloads/Memory/ScratchBufferWorkload.cs) · [Benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Memory/ScratchBufferBenchmarks.cs)

## Benchmark methodology

Each operation fills and sums 16 or 256 integers. Allocation, writing and reading are inside the timed boundary. The stack path enforces a 256-element limit, so its scratch allocation is at most 1 KiB per invocation. Both span variants share their fill-and-sum function. The standard profile measures in a separate Release process and records managed allocation and GC counts through MemoryDiagnoser. [Equivalence tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/ScratchBufferWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo memory.stack-buffer
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run memory.stack-buffer --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md). The CLI reports the artifact directory. See the [measurement guide](../../../MEASUREMENT.md) for the run profiles.

## Actual measured results

BenchmarkDotNet standard run `20261215T144331816Z-5ec2a6d722af43d7840c0d3d53f8ea14` ran on 2026-12-15 14:43:31–14:44:54 UTC. Environment was Ubuntu 24.04.5 LTS in Docker on WSL2, an Intel Core i7-11800H, 15.49 GiB visible RAM, SDK 10.0.405, runtime .NET 10.0.16, Release `net10.0` and BenchmarkDotNet 0.15.8.

Source SHA-256 `3f0eb5c515b3fc69258ce7aa39cc86fdbae9491a1ba9fb9fe4524727c468a524`. Each case used 6–9 warmups and 18 actual iterations, retaining 18 samples. See `artifacts/runs/20261215T144331816Z-5ec2a6d722af43d7840c0d3d53f8ea14/` for the manifest, full JSON, Markdown report, native observations and checksums.

Time and allocation are per reported operation. Error is the BenchmarkDotNet confidence interval half-width. Ratio divides Mean by the baseline Mean for the same parameters. GC columns count collections per 1,000 operations.

### Scratch storage

The reported unit is **scratch buffer processed**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | HeapArray (baseline) | 19.31 | 18.36 | 3.337 | 3.57 | 1 | 88 | 0.006993 | 0 | 0 | 18 |
| Size=16 | HeapSpan | 17.14 | 16.76 | 1.247 | 1.334 | 0.8876 | 88 | 0.006958 | 0 | 0 | 18 |
| Size=16 | StackSpan | 13.13 | 12.83 | 1.037 | 1.11 | 0.6796 | 0 | 0 | 0 | 0 | 18 |
| Size=256 | HeapArray (baseline) | 277.5 | 276.2 | 25.09 | 26.85 | 1 | 1,048 | 0.08306 | 0 | 0 | 18 |
| Size=256 | HeapSpan | 426.9 | 390.9 | 79.17 | 84.71 | 1.539 | 1,048 | 0.08283 | 0 | 0 | 18 |
| Size=256 | StackSpan | 318 | 310.3 | 53.03 | 56.75 | 1.146 | 0 | 0 | 0 | 0 | 18 |

## Result interpretation

For 256 integers, the heap array, heap span and stack span took 277.5 ns, 426.9 ns and 318 ns, with 1,048, 1,048 and 0 managed B per operation. The heap span retains the cost of the array that backs it. The stack path uses 1 KiB of scratch capacity at this parameter. BenchmarkDotNet flagged 1 case for possible multimodality in this session.

The comparison can show an allocation difference and runtime differences between array and span iteration. The fixed-purpose stack variant trades heap allocation for a use of the current stack frame.

## CPU and memory considerations

All values are written before reading. The stack block is local to the call and counts toward its stack usage, which also includes other frames and locals. Keep the bound conservative and avoid repeated stack allocation inside an enclosing loop. [C# stackalloc reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/stackalloc)

## Trade-offs

A span provides an indexable slice over its storage. Heap arrays suit wider ownership and longer lifetimes. Stack storage is useful for short-lived bounded buffers.

## Common mistakes

Comparing a zero-initialized heap array with uninitialized stack contents changes the result. Unbounded input sizes put application stack depth at risk.

## When to use

Use a bounded stack buffer for a small synchronous scratch operation with a short lifetime.

## When not to use

Use heap storage or an owned buffer for an unbounded allocation, a deep call chain or data that must outlive the method.
