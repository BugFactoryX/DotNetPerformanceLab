# Delimited integer parsing

## Problem statement

Parse a comma-delimited text record of nonnegative 32-bit integers and return its count and 64-bit sum.

## Technical background and implementations

The split baseline materializes an array of token strings. The substring variant scans delimiters and materializes each token as needed. The `ReadOnlySpan<char>` variant advances across slices of the existing string. All paths use invariant parsing, the same count and sum, and the same invalid-record result. Empty fields, signs, whitespace, overflow and trailing NULs invalidate the record. [Parser](../../../../src/DotNetPerformanceLab.Workloads/Memory/SegmentParser.cs) · [Benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Memory/SegmentParseBenchmarks.cs)

## Benchmark methodology

One operation returns a result for one record of 16, 256 or 4,096 deterministic integers. Setup builds the record once. The timed method includes tokenization, parsing and computing the result. BenchmarkDotNet consumes the returned value. MemoryDiagnoser records managed allocation and GC counts. Malformed input and representable extremes are covered separately in deterministic tests. [Equivalence tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/SegmentParserTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo memory.segment-parse
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run memory.segment-parse --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md) with the pinned SDK. See [Measurement methodology](../../../MEASUREMENT.md) for run profiles and output.

## Actual measured results

BenchmarkDotNet standard run `20261215T135031856Z-aa98b9f86dcf40caae9f8564af2ddf17` on 2026-12-15 13:50:31 through 2026-12-15 13:52:09 UTC. The run used Release, Ubuntu 24.04.5 LTS in Docker on WSL2, an Intel Core i7-11800H, 15.49 GiB visible RAM, SDK 10.0.405, .NET 10.0.16 and BenchmarkDotNet 0.15.8.

Source SHA-256 `5247ed20f43309ed669619ef43c794091fb865e1b88e8d93782b6917c11504e4`. The run retained 13–18 samples per case after 7–9 warmups and 14–18 actual iterations. The artifact bundle is `artifacts/runs/20261215T135031856Z-aa98b9f86dcf40caae9f8564af2ddf17/`. Its `report.md` and `results.json` contain all metrics. The bundle also includes the manifest, native reports and checksums.

Times and B/op are per complete input. Error is the BenchmarkDotNet confidence interval half-width. GC columns count collections per 1,000 operations.

| Integers | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 16 | Split (baseline) | 374.3 | 370.7 | 24.47 | 26.18 | 1 | 792 | 0.06285 | 0 | 0 | 18 |
| 16 | Substring | 311.9 | 307.6 | 9.6 | 9.859 | 0.8332 | 640 | 0.05068 | 0 | 0 | 17 |
| 16 | Span | 170.1 | 169.7 | 4.03 | 4.138 | 0.4544 | 0 | 0 | 0 | 0 | 17 |
| 256 | Split (baseline) | 5,321 | 5,311 | 104 | 92.19 | 1 | 12,312 | 0.9685 | 0.02252 | 0 | 14 |
| 256 | Substring | 4,899 | 4,871 | 139.8 | 143.6 | 0.9207 | 10,240 | 0.8073 | 0 | 0 | 17 |
| 256 | Span | 2,721 | 2,703 | 104.8 | 112.2 | 0.5113 | 0 | 0 | 0 | 0 | 18 |
| 4,096 | Split (baseline) | 89,110 | 88,180 | 3,237 | 3,324 | 1 | 196,632 | 15.46 | 6.384 | 0 | 17 |
| 4,096 | Substring | 88,750 | 88,910 | 3,547 | 3,795 | 0.996 | 163,840 | 12.84 | 0 | 0 | 18 |
| 4,096 | Span | 51,610 | 51,820 | 1,002 | 836.9 | 0.5792 | 0 | 0 | 0 | 0 | 13 |

## Result interpretation

At 4,096 integers, Split allocated 196,632 B per record and Substring allocated 163,840 B. Span allocated 0 B. The mean times were 89.11 µs, 88.75 µs and 51.61 µs, respectively. The BenchmarkDotNet confidence intervals for Split and Substring overlap at this size. Span recorded zero allocation and zero collections across all tested sizes in this session.

The hypothesis is that spans remove token-string allocation. The time benefit depends on delimiter scanning, parse cost and input size. Production datasets with malformed records can change the balance through early termination.

## CPU and memory considerations

The split and substring variants allocate at different points in the pipeline. The span variant retains access to the original string for the duration of a call. Managed allocated bytes are per complete input, and GC counts are per 1,000 operations.

## Trade-offs

`Split` produces materialized tokens for subsequent reuse. Manual scans need explicit validation and cursor handling. Spans work well when the caller can consume transient slices within the input's lifetime.

## Common mistakes

Timing input creation, accepting different number formats, or computing the record summary in only one variant changes the comparison.

## When to use

Consider span parsing when valid records are processed continuously and intermediate token strings have no consumer.

## When not to use

Consider retaining token strings when callers need persistent tokens or an API requires strings. Other formats, streaming across buffer boundaries and UTF-8 input require their own contracts.

## Console capture

The README screenshots show a separate standard run, `20261216T085952806Z-55afad806a49466fbc44bb7cb0be526b`, with nine measured cases. The Release run used .NET 10.0.16 and BenchmarkDotNet 0.15.8 on an Intel Core i7-11800H in an Ubuntu 24.04.5 LTS container under WSL2. Its source SHA-256 is `5155e567ac72c5c4010d8c775548b060427ed4d3e51e62c8c81d5ec3dae0c346`. The local bundle under `artifacts/runs/20261216T085952806Z-55afad806a49466fbc44bb7cb0be526b/` retains the normalized results, native exports and ten verified file digests.
