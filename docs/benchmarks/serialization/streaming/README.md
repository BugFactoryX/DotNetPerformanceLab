# Buffered and streaming JSON aggregation

## Problem statement

Array aggregation needs only a running summary. Measure the effect of holding the full typed array or DOM versus consuming rows incrementally while preserving the answer.

## Technical background

JSON aggregation needs a single pass and a bounded summary. Allocation per operation and the peak resident footprint describe different properties.

## Actual implementation

The buffered path deserializes a full typed array. The DOM path parses a JsonDocument and deserializes each element. The stream path deserializes the full array from a MemoryStream. DeserializeAsyncEnumerable and a contiguous Utf8JsonReader consume typed rows one at a time. Every path returns row count, ID and value sums, label character count and null label count. A JSON null root and an empty array both represent zero input rows. [JSON workload](../../../../src/DotNetPerformanceLab.Workloads/Serialization/JsonDataWorkload.cs) · [Equivalence tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/JsonDataWorkloadTests.cs)

### Baseline implementation

The buffered path creates the complete DataRow array from contiguous UTF-8 bytes and then computes its summary.

### Alternative implementations

The DOM route inspects the full JSON document. The stream and async enumerable routes exercise MemoryStream input. The direct reader walks the already available byte buffer.

## Benchmark methodology

Full typed deserialization from UTF-8 bytes is the baseline. The inputs are deterministic arrays of 16 or 8,192 rows already available in memory. Streams are created inside the timed operation where applicable and wrap the same bytes. Logical input MiB/s and rows/s use the fully processed document. Separate fresh child probes sample initial and peak OS working set for the large input three times per variant. Another three children per variant measure process-wide CPU time over 64 full aggregations after eight warmup operations. These process diagnostics are separate from BenchmarkDotNet’s timed samples. [Measurement methodology](../../../MEASUREMENT.md)

## Execution instructions

Use the repository root and the SDK pinned by the solution.

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo serialization.streaming
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run serialization.streaming --profile standard
```

Open the guide from the registered console menu or use the CLI `docs` command for the same ID. [Getting started](../../../GETTING_STARTED.md)

## Actual measured results

BenchmarkDotNet standard run `20261216T071815215Z-ff2b356104c849b8b87caa4d44063b3b` completed at 2026-12-16 07:23:57 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, 11th Gen Intel Core i7-11800H, x64, 16 logical processors and 15.49 GiB visible RAM. SDK 10.0.405, .NET 10.0.16 and BenchmarkDotNet 0.15.8.

Source SHA-256 `47f9beca622aa836f8c8d48fe82d93295bc8583b984fc9d16c425269ea1900c6`. The evidence bundle is `artifacts/runs/20261216T071815215Z-ff2b356104c849b8b87caa4d44063b3b/`. It includes the source manifest, normalized metrics, underlying BenchmarkDotNet exports and runner logs, and 12 file checksums.

Ratio divides the row mean by the baseline mean for the same operation and parameters. GC columns count collections per 1,000 operations. MiB/s divides this row’s payload bytes by elapsed seconds and 1,048,576. The allocation column reports managed bytes per operation.

Error is half the width of BenchmarkDotNet’s 99.9% confidence interval. [BenchmarkDotNet jobs](https://benchmarkdotnet.org/articles/configs/jobs.html)

Rows/s represents logical work per second and can be compared when payload sizes differ.

BenchmarkDotNet flagged 4 distribution warnings.

### JSON array aggregation

| Parameters | Variant | Mean (µs) | Median (µs) | Error (µs) | StdDev (µs) | Ratio | Allocated (B) | Gen0 / Gen1 / Gen2 | Payload (B) | MiB/s | Rows/s | Samples |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | Buffered (baseline) | 11.17 | 10.93 | 2.082 | 2.138 | 1 | 2,040 | 0.1372 / 0 / 0 | 686 | 58.59 | 1,432,870 | 17 |
| Size=16 | Document | 11.37 | 9.392 | 4.434 | 4.745 | 1.019 | 1,160 | 0.0908 / 0 / 0 | 686 | 57.52 | 1,406,648 | 18 |
| Size=16 | Stream | 9.964 | 10.66 | 2.337 | 2.501 | 0.8923 | 2,104 | 0.1516 / 0 / 0 | 686 | 65.66 | 1,605,823 | 18 |
| Size=16 | AsyncEnumerable | 6.669 | 6.674 | 0.5876 | 0.5771 | 0.5973 | 2,424 | 0.1712 / 0 / 0 | 686 | 98.09 | 2,399,002 | 16 |
| Size=16 | Reader | 12.16 | 12.33 | 1.855 | 1.985 | 1.089 | 1,088 | 0.06531 / 0 / 0 | 686 | 53.81 | 1,315,934 | 18 |
| Size=8192 | Buffered (baseline) | 2,127 | 2,015 | 258.3 | 276.4 | 1 | 765,920 | 37.04 / 0 / 0 | 370,449 | 166.1 | 3,850,857 | 18 |
| Size=8192 | Document | 6,807 | 6,897 | 1,501 | 1,606 | 3.2 | 568,600 | 27.03 / 0 / 0 | 370,449 | 51.9 | 1,203,425 | 18 |
| Size=8192 | Stream | 5,465 | 5,558 | 1,473 | 1,576 | 2.569 | 765,984 | 0 / 0 / 0 | 370,449 | 64.64 | 1,498,955 | 18 |
| Size=8192 | AsyncEnumerable | 7,227 | 7,122 | 2,296 | 2,457 | 3.397 | 577,920 | 43.96 / 0 / 0 | 370,449 | 48.89 | 1,133,545 | 18 |
| Size=8192 | Reader | 3,737 | 3,609 | 383.3 | 376.4 | 1.757 | 568,528 | 31.25 / 0 / 0 | 370,449 | 94.54 | 2,192,110 | 16 |

### Individual process memory and CPU diagnostics

The working-set observations cover one aggregation of the 370,449-byte, 8,192-row payload in a fresh child. The initial reading follows input loading. OS high-water mark includes the runtime and input. Each CPU sample aggregates the same document 64 times after eight warmups. CPU records process user and kernel time, including in-window runtime and GC work. CPU and elapsed medians below are divided by 64.

| Variant | Initial working set median (MiB) | Peak working set median (MiB) | Peak range (MiB) | CPU median (ms/array) | Elapsed median (ms/array) | Samples per diagnostic |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Buffered | 25.84 | 37.23 | 37.14–37.44 | 21.99 | 15.78 | 3 |
| Document | 26.03 | 38.55 | 38.39–38.57 | 33.14 | 24.99 | 3 |
| Stream | 26.05 | 37.45 | 37.11–37.53 | 29.29 | 21.62 | 3 |
| AsyncEnumerable | 25.98 | 37.3 | 37.25–37.39 | 31.53 | 22.22 | 3 |
| Reader | 25.76 | 36.87 | 36.71–36.88 | 30.98 | 22.52 | 3 |

## Result interpretation

At 8,192 rows, Buffered had the lowest observed BenchmarkDotNet mean at 2.13 ms. AsyncEnumerable used 577,920 B per operation versus 765,920 B for Buffered and took 7.23 ms on average. Reader used 568,528 B with a mean of 3.74 ms. At 16 rows, AsyncEnumerable had the lowest observed mean and allocated more bytes than Buffered. Choose the API based on both input size and the lifetime of the rows.

In the separate large-input CPU experiment, Buffered used a median of 21.99 ms of process CPU per array and AsyncEnumerable used 31.53 ms. Median process peaks ranged from 36.87 MiB for Reader to 38.55 MiB for Document. AsyncEnumerable had a 37.30 MiB median peak versus 37.23 MiB for Buffered in this three-sample probe. The observed drop in cumulative managed allocation for the incremental path came with a similar process peak on this input.

## CPU and memory considerations

Rows allocated by an incremental reader can become collectible sooner than rows retained in a full array. The contiguous-reader demonstration still holds the full UTF-8 buffer. The process peak includes runtime, input pages, serializer code and workload. It describes the whole child and has OS-level granularity.

## Trade-offs

Incremental processing can bound the number of live typed elements. Whole-graph deserialization is convenient for repeated passes. DOM parsing preserves the ability to inspect arbitrary tokens and adds a representation to traverse.

## Common mistakes

Count the same fields in each variant. Keep process peak working set and cumulative managed allocation in their reported units.

## When to use

Use incremental deserialization for one-pass aggregates where the input naturally arrives in a stream or the graph would otherwise remain live.

## When not to use

When downstream processing requires random access to every typed row, include the required retained collection in a new end-to-end comparison.

## Further reading

- [Benchmark catalog](../../../BENCHMARK_INDEX.md)

- [JsonSerializer.DeserializeAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializer.deserializeasyncenumerable)
- [File and stream I/O benchmark](../file-io/README.md)
