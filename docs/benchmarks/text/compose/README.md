# String construction

## Problem statement

Build the same string from ordered fragments, comparing a fixed expression with dynamically sized collections.

## Technical background and implementations

For four runtime string fragments, compare a `+` expression, a StringBuilder, interpolation and the four-string `string.Concat` overload. For batch input, compare repeated `+=`, a StringBuilder, a sized StringBuilder and `string.Concat(string[])`. Both builder variants include `ToString()`. The sized variant includes the prepass that computes capacity. [Workload](../../../../src/DotNetPerformanceLab.Workloads/Text/StringConstruction.cs) · [Benchmark classes](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Text)

## Benchmark methodology

| Group | Timed unit | Input |
| --- | --- | --- |
| Four fragments | Return one string | Four runtime values, each 4 or 16 characters, with `+` as the baseline |
| Repeated construction | Return one string | 8, 64 or 512 ordered 64-character fragments, with repeated `+=` as the baseline |

Setup constructs all fragments before timing. Each method preserves order and every character. The engine consumes the returned string and records allocation and GC counts through MemoryDiagnoser. The tests include empty strings and supplementary Unicode characters. [Equivalence tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/StringConstructionTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo text.compose
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run text.compose --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md) with the pinned SDK. See [Measurement methodology](../../../MEASUREMENT.md) for the artifact and profile contract.

## Actual measured results

BenchmarkDotNet standard run `20261215T135209744Z-18ae4f70c44544a4af9af54616cbc32c` on 2026-12-15 13:52:09 through 2026-12-15 13:55:51 UTC. The run used Release, Ubuntu 24.04.5 LTS in Docker on WSL2, an Intel Core i7-11800H, 15.49 GiB visible RAM, SDK 10.0.405, .NET 10.0.16 and BenchmarkDotNet 0.15.8.

Source SHA-256 `5247ed20f43309ed669619ef43c794091fb865e1b88e8d93782b6917c11504e4`. The run retained 16–18 samples per case after 6–9 warmups and 18 actual iterations. The artifact bundle is `artifacts/runs/20261215T135209744Z-18ae4f70c44544a4af9af54616cbc32c/`. Its `report.md` and `results.json` contain all metrics. The bundle also includes the manifest, native reports and checksums.

Times and B/op are per returned string. Error is the BenchmarkDotNet confidence interval half-width. GC columns count collections per 1,000 operations.

### Four fragments

| Characters per fragment | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 4 | Plus (baseline) | 14.92 | 14.76 | 1.108 | 1.186 | 1 | 56 | 0.004425 | 0 | 0 | 18 |
| 4 | Builder | 27.71 | 27.38 | 1.602 | 1.646 | 1.857 | 160 | 0.01273 | 0 | 0 | 17 |
| 4 | Interpolation | 16.34 | 16.21 | 1.415 | 1.515 | 1.095 | 56 | 0.004451 | 0 | 0 | 18 |
| 4 | Concat | 15.09 | 14.99 | 0.8092 | 0.831 | 1.011 | 56 | 0.004423 | 0 | 0 | 17 |
| 16 | Plus (baseline) | 18.63 | 18.46 | 1.057 | 1.086 | 1 | 152 | 0.01204 | 0 | 0 | 17 |
| 16 | Builder | 72.85 | 71.65 | 3.435 | 3.676 | 3.909 | 496 | 0.0395 | 0 | 0 | 18 |
| 16 | Interpolation | 25.24 | 24.5 | 4.042 | 4.151 | 1.354 | 152 | 0.01209 | 0 | 0 | 17 |
| 16 | Concat | 37.16 | 35.84 | 13.6 | 14.55 | 1.994 | 152 | 0.01208 | 0 | 0 | 18 |

### Repeated construction

| Fragments | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 8 | PlusLoop (baseline) | 377 | 378.2 | 36.63 | 35.98 | 1 | 4,648 | 0.3704 | 0 | 0 | 16 |
| 8 | Builder | 537.8 | 549.9 | 112.5 | 120.4 | 1.426 | 2,432 | 0.193 | 0 | 0 | 18 |
| 8 | PresizedBuilder | 233.2 | 172.9 | 96.27 | 103 | 0.6184 | 2,144 | 0.1707 | 0 | 0 | 18 |
| 8 | Concat | 105 | 103.3 | 12.38 | 13.25 | 0.2785 | 1,048 | 0.08337 | 0 | 0 | 18 |
| 64 | PlusLoop (baseline) | 25,800 | 19,760 | 10,650 | 11,390 | 1 | 267,624 | 21.31 | 0.3404 | 0 | 18 |
| 64 | Builder | 3,017 | 2,895 | 434 | 426.2 | 0.117 | 16,984 | 1.353 | 0.03867 | 0 | 16 |
| 64 | PresizedBuilder | 2,397 | 2,469 | 408.2 | 436.7 | 0.09293 | 16,480 | 1.31 | 0.0168 | 0 | 18 |
| 64 | Concat | 1,127 | 1,157 | 150.1 | 160.6 | 0.04367 | 8,216 | 0.653 | 0 | 0 | 18 |
| 512 | PlusLoop (baseline) | 2,193,000 | 2,214,000 | 138,300 | 148,000 | 1 | 16,822,120 | 1,328 | 210.9 | 0 | 18 |
| 512 | Builder | 15,570 | 14,570 | 2,772 | 2,966 | 0.007103 | 146,880 | 11.68 | 2.891 | 0 | 18 |
| 512 | PresizedBuilder | 7,922 | 7,911 | 439.9 | 432.1 | 0.003613 | 131,168 | 10.39 | 0 | 0 | 16 |
| 512 | Concat | 6,686 | 6,689 | 353.6 | 378.4 | 0.003049 | 65,560 | 5.19 | 0 | 0 | 18 |

## Result interpretation

For four 4-character fragments, the mean was 14.92 ns with `+` and 15.09 ns with `string.Concat`. Both allocated 56 B per string and their confidence intervals overlap. With 512 fragments, repeated `+=` took 2.193 ms and allocated 16,822,120 B. Its alternatives took 15.57 µs for StringBuilder, 7.922 µs for the presized builder, and 6.686 µs for array `string.Concat`. The presized figure includes the pass that calculates capacity. BenchmarkDotNet flagged possible multimodality in two cases in this session.

The hypothesis is that fixed expressions may lower to nearly identical code while repeated concatenation makes intermediate strings. Test between size groups only with the declared operation and input size in view.

## CPU and memory considerations

Every variant returns a new result for the measured sets of fragments. Repeated allocation and copying can add work in the loop. Pre-sizing adds a traversal in exchange for capacity information. Managed allocation includes the final result and temporary objects.

## Trade-offs

A fixed expression is compact for a few known pieces. `string.Concat(string[])` can use an existing array of strings. A builder supports conditional, incremental and heterogeneous construction. The scenario puts all comparisons on ordered, non-null string fragments.

## Common mistakes

Leaving out `ToString()`, treating constants as runtime strings, or comparing output with different separators changes the work. Compiler lowering can make two syntaxes equivalent in one group and different in another.

## When to use

Use the fixed group for simple expressions. Refer to the batch group when deciding how to build a complete string from many existing fragments.

## When not to use

Streaming, formatting values, escaping and culture-dependent text are different workloads. Consider writing to the destination directly when materializing a complete string is unnecessary.
