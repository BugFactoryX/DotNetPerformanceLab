# System.Text.Json and Newtonsoft.Json

## Problem statement

A service migrating between JSON libraries needs separate read and write costs for small messages and object graphs. Compare the libraries on one contract so property names, values and null handling cannot explain a timing difference.

## Technical background

Both libraries map JSON tokens into the same CLR graph. This study includes any per-call adapter setup and measures the string API boundaries explicitly.

## Actual implementation

Both adapters use camel-case properties, include nulls, and bind to the same CLR types without type-name metadata. The deterministic inputs are one DTO, a 64-row snapshot with four nested collections, and an 8,192-row snapshot with 32 nested collections. The equivalence tests read each library’s output with the other library and compare the typed content. [Serialization benchmark host](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Serialization) · [Codec tests](../../../../tests/DotNetPerformanceLab.CliTests/SerializationCodecTests.cs)

### Baseline implementation

System.Text.Json uses JsonSerializer with reused camel-case options and binds directly to the fixture type.

### Alternative implementations

Newtonsoft.Json uses the matching Newtonsoft contract resolver through JsonConvert and reads and writes the same typed fixtures.

## Benchmark methodology

System.Text.Json is the baseline in both directions. Each timed write returns a UTF-16 JSON string. Each timed read starts from the same prebuilt UTF-16 JSON string and returns the materialized graph. Reused options and the Newtonsoft contract resolver are prepared in setup. The benchmark uses the direct JsonSerializer string API and the JsonConvert convenience methods, which create a configured serializer on each call. BenchmarkDotNet warms the adapters before the standard sample. Reported MiB/s uses the actual equivalent UTF-8 document size. [Measurement methodology](../../../MEASUREMENT.md) · [JsonConvert implementation](https://github.com/JamesNK/Newtonsoft.Json/blob/13.0.4/Src/Newtonsoft.Json/JsonConvert.cs)

## Execution instructions

Use the repository root and the SDK pinned by the solution.

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo serialization.json-libraries
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run serialization.json-libraries --profile standard
```

Open the guide from the registered console menu or use the CLI `docs` command for the same ID. [Getting started](../../../GETTING_STARTED.md)

## Actual measured results

BenchmarkDotNet standard run `20261216T073048390Z-1b05f4e36cf84fa1a2dac468c29de811` completed at 2026-12-16 07:32:58 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, 11th Gen Intel Core i7-11800H, x64, 16 logical processors and 15.49 GiB visible RAM. SDK 10.0.405, .NET 10.0.16 and BenchmarkDotNet 0.15.8.

Source SHA-256 `47f9beca622aa836f8c8d48fe82d93295bc8583b984fc9d16c425269ea1900c6`. The evidence bundle is `artifacts/runs/20261216T073048390Z-1b05f4e36cf84fa1a2dac468c29de811/`. It includes the source manifest, normalized metrics, underlying BenchmarkDotNet exports and runner logs, and 14 file checksums.

Ratio divides the row mean by the baseline mean for the same operation and parameters. GC columns count collections per 1,000 operations. MiB/s divides this row’s payload bytes by elapsed seconds and 1,048,576. The allocation column reports managed bytes per operation.

Error is half the width of BenchmarkDotNet’s 99.9% confidence interval. [BenchmarkDotNet jobs](https://benchmarkdotnet.org/articles/configs/jobs.html)

BenchmarkDotNet flagged 2 distribution warnings.

### JSON serialization

| Parameters | Variant | Mean (µs) | Median (µs) | Error (µs) | StdDev (µs) | Ratio | Allocated (B) | Gen0 / Gen1 / Gen2 | Payload (B) | MiB/s | Samples |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Shape=Dto | SystemTextJson (baseline) | 0.1921 | 0.1924 | 0.007546 | 0.007411 | 1 | 112 | 0.008867 / 0 / 0 | 44 | 218.5 | 16 |
| Shape=Dto | NewtonsoftJson | 0.3864 | 0.3881 | 0.01785 | 0.0167 | 2.012 | 1,456 | 0.1146 / 0 / 0 | 44 | 108.6 | 15 |
| Shape=Nested | SystemTextJson (baseline) | 12.03 | 9.002 | 5.248 | 5.615 | 1 | 6,200 | 0.4699 / 0 / 0 | 2,931 | 232.3 | 18 |
| Shape=Nested | NewtonsoftJson | 16.64 | 16.66 | 0.8974 | 0.8814 | 1.383 | 18,624 | 1.455 / 0 / 0 | 2,931 | 167.9 | 16 |
| Shape=LargeGraph | SystemTextJson (baseline) | 1,076 | 1,047 | 69.25 | 64.78 | 1 | 743,736 | 163.5 / 163.5 / 163.5 | 371,460 | 329.3 | 15 |
| Shape=LargeGraph | NewtonsoftJson | 2,240 | 2,257 | 77.51 | 76.13 | 2.082 | 1,894,539 | 257.4 / 198 / 168.3 | 371,460 | 158.2 | 16 |

### JSON deserialization

| Parameters | Variant | Mean (µs) | Median (µs) | Error (µs) | StdDev (µs) | Ratio | Allocated (B) | Gen0 / Gen1 / Gen2 | Payload (B) | MiB/s | Samples |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Shape=Dto | SystemTextJson (baseline) | 0.2506 | 0.2472 | 0.01397 | 0.01494 | 1 | 80 | 0.005788 / 0 / 0 | 44 | 167.4 | 18 |
| Shape=Dto | NewtonsoftJson | 0.6258 | 0.6245 | 0.02652 | 0.02837 | 2.497 | 2,688 | 0.2137 / 0 / 0 | 44 | 67.05 | 18 |
| Shape=Nested | SystemTextJson (baseline) | 18.47 | 18.13 | 1.564 | 1.673 | 1 | 7,328 | 0.5376 / 0 / 0 | 2,931 | 151.3 | 18 |
| Shape=Nested | NewtonsoftJson | 30.33 | 29.84 | 1.524 | 1.565 | 1.642 | 12,472 | 0.8709 / 0 / 0 | 2,931 | 92.16 | 17 |
| Shape=LargeGraph | SystemTextJson (baseline) | 1,993 | 1,957 | 116.4 | 119.5 | 1 | 775,048 | 41.67 / 0 / 0 | 371,460 | 177.8 | 17 |
| Shape=LargeGraph | NewtonsoftJson | 3,745 | 3,683 | 282.6 | 302.4 | 1.879 | 1,170,312 | 81.08 / 54.05 / 0 | 371,460 | 94.59 | 18 |

## Result interpretation

System.Text.Json had lower observed mean time and managed allocation in both directions for each of the three shapes. With the 371,460-byte large graph, System.Text.Json wrote in 1.08 ms and read in 1.99 ms. Newtonsoft.Json wrote in 2.24 ms and read in 3.75 ms. Large-graph write allocation was 743,736 B for System.Text.Json and 1,894,539 B for Newtonsoft.Json. Both readers materialized the same graph.

The simple DTO measured 44 bytes after conversion to UTF-8. At this scale fixed adapter costs are prominent. The nested write baseline varied more than the other rows in its group. These results cover the matched contracts and convenience APIs measured here. Existing custom converters or a different API boundary can change the relative costs.

## CPU and memory considerations

Formatting and parsing consume CPU. Strings, converter activity and graph materialization can all add managed allocations. Allocation per operation describes traffic through the managed heap. Concurrent live objects and peak resident memory need separate measurements.

## Trade-offs

System.Text.Json is part of .NET. Newtonsoft.Json can help preserve an existing contract, converter or supported behavior. Coverage here is limited to the fixture’s typed values and schema.

## Common mistakes

Keep JSON naming and null field policies matched when comparing libraries. A change to the string or byte API boundary changes the workload being timed.

## When to use

Use this comparison to evaluate a serializer for a typed contract after cross-reading representative documents.

## When not to use

For dynamic contracts, custom converters, cold activation or UTF-8 transport APIs, measure those paths with their own fixtures.

## Further reading

- [Benchmark catalog](../../../BENCHMARK_INDEX.md)

- [Newtonsoft.Json package](https://www.nuget.org/packages/Newtonsoft.Json/13.0.4)
- [System.Text.Json documentation](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/overview)
