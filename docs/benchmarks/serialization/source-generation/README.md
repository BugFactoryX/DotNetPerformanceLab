# Reflection and source-generated JSON

## Problem statement

A JSON source generator can move metadata work into compilation. The shipping choice depends on what remains in warmed serialization and deserialization once each implementation has already resolved its contract.

## Technical background

The reflection path constructs metadata from CLR types at runtime. The generated context can provide metadata and optimized logic for supported writes.

## Actual implementation

The shared JsonSerializerContext declares metadata and serialization generation for the snapshot, nested object and array types. Both paths use the canonical camel-case contract and include null values. The warmed classes use deterministic snapshots of 16 and 512 rows. [Source-generated JSON context](../../../../src/DotNetPerformanceLab.Workloads/Serialization/LabJsonContext.cs) · [Serialization benchmark host](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Serialization)

### Baseline implementation

The reflection adapter reuses its options and measures a warmed document read or write.

### Alternative implementations

The generated adapter uses the matching JsonTypeInfo from LabJsonContext for the same UTF-8 bytes and graph types.

## Benchmark methodology

Reflection with reused options is the baseline for each graph size and direction. Serialization returns UTF-8 owned bytes. Deserialization consumes the same canonical bytes and returns a typed graph. Metadata cache warmup occurs before samples. The separate first-use scenario measures fresh child processes and exercises published compatibility. [Measurement methodology](../../../MEASUREMENT.md)

## Execution instructions

Use the repository root and the SDK pinned by the solution.

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo serialization.source-generation
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run serialization.source-generation --profile standard
```

Open the guide from the registered console menu or use the CLI `docs` command for the same ID. [Getting started](../../../GETTING_STARTED.md)

## Actual measured results

BenchmarkDotNet standard run `20261216T071427958Z-60820106057b407c8f80b54247a7be2e` completed at 2026-12-16 07:18:14 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, 11th Gen Intel Core i7-11800H, x64, 16 logical processors and 15.49 GiB visible RAM. SDK 10.0.405, .NET 10.0.16 and BenchmarkDotNet 0.15.8.

Source SHA-256 `47f9beca622aa836f8c8d48fe82d93295bc8583b984fc9d16c425269ea1900c6`. The evidence bundle is `artifacts/runs/20261216T071427958Z-60820106057b407c8f80b54247a7be2e/`. It includes the source manifest, normalized metrics, underlying BenchmarkDotNet exports and runner logs, and 14 file checksums.

Ratio divides the row mean by the baseline mean for the same operation and parameters. GC columns count collections per 1,000 operations. MiB/s divides this row’s payload bytes by elapsed seconds and 1,048,576. The allocation column reports managed bytes per operation.

Error is half the width of BenchmarkDotNet’s 99.9% confidence interval. [BenchmarkDotNet jobs](https://benchmarkdotnet.org/articles/configs/jobs.html)

BenchmarkDotNet flagged 3 distribution warnings.

### JSON metadata serialization

| Parameters | Variant | Mean (µs) | Median (µs) | Error (µs) | StdDev (µs) | Ratio | Allocated (B) | Gen0 / Gen1 / Gen2 | Payload (B) | MiB/s | Samples |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | Reflection (baseline) | 8.614 | 8.681 | 0.9062 | 0.89 | 1 | 1,200 | 0.08967 / 0 / 0 | 857 | 94.88 | 16 |
| Size=16 | Generated | 3.279 | 3.429 | 0.5848 | 0.6258 | 0.3807 | 888 | 0.06279 / 0 / 0 | 857 | 249.2 | 18 |
| Size=512 | Reflection (baseline) | 119.2 | 108.1 | 30.4 | 31.22 | 1 | 23,112 | 1.786 / 0 / 0 | 22,770 | 182.2 | 17 |
| Size=512 | Generated | 93.97 | 92.57 | 7.215 | 7.409 | 0.7886 | 22,800 | 1.616 / 0 / 0 | 22,770 | 231.1 | 17 |

### JSON metadata deserialization

| Parameters | Variant | Mean (µs) | Median (µs) | Error (µs) | StdDev (µs) | Ratio | Allocated (B) | Gen0 / Gen1 / Gen2 | Payload (B) | MiB/s | Samples |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | Reflection (baseline) | 14.06 | 15.69 | 4.209 | 4.503 | 1 | 2,672 | 0.2126 / 0 / 0 | 857 | 58.12 | 18 |
| Size=16 | Generated | 10.88 | 11.11 | 0.9286 | 0.9936 | 0.7735 | 2,672 | 0.2111 / 0 / 0 | 857 | 75.14 | 18 |
| Size=512 | Reflection (baseline) | 273.2 | 280 | 53.47 | 57.21 | 1 | 49,456 | 3.086 / 0 / 0 | 22,770 | 79.49 | 18 |
| Size=512 | Generated | 362.8 | 358.7 | 71.78 | 76.8 | 1.328 | 49,456 | 2.976 / 0 / 0 | 22,770 | 59.86 | 18 |

## Result interpretation

Generated serialization used 312 fewer managed bytes per document at both sizes. At 16 rows, its mean was 3.28 µs versus 8.61 µs for reflection. At 512 rows, the observed means were 94.0 and 119.2 µs respectively.

The warmed read results depend on the fixture size. At 16 rows the generated mean was 10.9 µs versus 14.1 µs. At 512 rows it was 362.8 µs versus 273.2 µs. Both readers allocated 49,456 B for the larger graph. The larger reads had wide dispersion, so treat the ordering as an observation from this run. Compare the separate first-use results for decisions where initialization dominates. [First JSON use](../json-first-use/README.md)

## CPU and memory considerations

The generator can specialize supported serialization operations. Deserialization still tokenizes UTF-8 and constructs the same graph. Generated metadata and generated writing code can have different effects on CPU, managed allocations and published size.

## Trade-offs

Generated contexts add a compile-time type inventory and allow explicit metadata selection. A stable known type graph makes these costs easier to manage.

## Common mistakes

Use the separate process study when metadata initialization is part of the decision. Include the same graph materialization in both warmed reads.

## When to use

Use a JSON context when you know your document types at build time or need the generated contract for a trimmed deployment.

## When not to use

For arbitrary types discovered only at runtime, check whether you can supply metadata before committing to a generated-only contract.

## Further reading

- [Benchmark catalog](../../../BENCHMARK_INDEX.md)

- [Source generation in System.Text.Json](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/source-generation)
- [First-use benchmark](../json-first-use/README.md)
