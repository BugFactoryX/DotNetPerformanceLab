# UTF-16 strings and UTF-8 buffers

## Problem statement

The available input and required output representation determine whether JSON processing pays for UTF-16 to UTF-8 conversion. Measure costs with both ASCII and multibyte text.

## Technical background

.NET strings use UTF-16. A UTF-8 transport can make one or more conversions part of the end-to-end operation. Multibyte characters change the number of wire bytes per logical row.

## Actual implementation

The 256-row fixtures contain ASCII or Hungarian and Japanese labels, with null and empty labels. The reader runs with a string, prepared UTF-8, a string explicitly encoded before parsing, or direct Utf8JsonReader. The writer returns owned UTF-8 bytes after serializing a string and encoding it, serializing directly, or writing through Utf8JsonWriter and ArrayBufferWriter. One relaxed encoder is applied to all synthetic fixture paths so the Unicode payload contains multibyte text on the wire. [JSON byte workload](../../../../src/DotNetPerformanceLab.Workloads/Serialization/JsonDataWorkload.cs) · [Equivalence tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/JsonDataWorkloadTests.cs)

### Baseline implementation

The read baseline parses an existing string. The write baseline produces a string and converts it to owned UTF-8 bytes.

### Alternative implementations

The other routes start from bytes, encode explicitly, read tokens directly, or produce owned bytes through direct serializer and writer APIs.

## Benchmark methodology

String JSON is the read baseline and StringThenEncode is the write baseline. Input strings and native byte buffers are prepared in setup. Explicit conversions and the ownership copy from the direct writer occur in the timed operation. All read paths return the same aggregate. All write paths return the same bytes for both alphabets. Throughput uses the actual UTF-8 length. [Measurement methodology](../../../MEASUREMENT.md)

## Execution instructions

Use the repository root and the SDK pinned by the solution.

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo serialization.utf8
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run serialization.utf8 --profile standard
```

Open the guide from the registered console menu or use the CLI `docs` command for the same ID. [Getting started](../../../GETTING_STARTED.md)

## Actual measured results

BenchmarkDotNet standard run `20261216T072358043Z-24157400e1fc4b6993c11a8f3ad03a20` completed at 2026-12-16 07:26:47 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, 11th Gen Intel Core i7-11800H, x64, 16 logical processors and 15.49 GiB visible RAM. SDK 10.0.405, .NET 10.0.16 and BenchmarkDotNet 0.15.8.

Source SHA-256 `47f9beca622aa836f8c8d48fe82d93295bc8583b984fc9d16c425269ea1900c6`. The evidence bundle is `artifacts/runs/20261216T072358043Z-24157400e1fc4b6993c11a8f3ad03a20/`. It includes the source manifest, normalized metrics, underlying BenchmarkDotNet exports and runner logs, and 14 file checksums.

Ratio divides the row mean by the baseline mean for the same operation and parameters. GC columns count collections per 1,000 operations. MiB/s divides this row’s payload bytes by elapsed seconds and 1,048,576. The allocation column reports managed bytes per operation.

Error is half the width of BenchmarkDotNet’s 99.9% confidence interval. [BenchmarkDotNet jobs](https://benchmarkdotnet.org/articles/configs/jobs.html)

BenchmarkDotNet flagged 5 distribution warnings.

### UTF-8 input paths

| Parameters | Variant | Mean (µs) | Median (µs) | Error (µs) | StdDev (µs) | Ratio | Allocated (B) | Gen0 / Gen1 / Gen2 | Payload (B) | MiB/s | Samples |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Unicode=false | StringJson (baseline) | 122 | 110.3 | 36.77 | 39.34 | 1 | 24,552 | 1.908 / 0 / 0 | 11,246 | 87.9 | 18 |
| Unicode=false | Utf8Json | 155.1 | 165.5 | 58 | 62.06 | 1.271 | 24,552 | 1.839 / 0 / 0 | 11,246 | 69.14 | 18 |
| Unicode=false | EncodeThenRead | 169.6 | 164.1 | 49.44 | 52.9 | 1.39 | 35,824 | 2.427 / 0 / 0 | 11,246 | 63.22 | 18 |
| Unicode=false | Reader | 168.4 | 142.4 | 64.78 | 66.53 | 1.381 | 17,744 | 1.242 / 0 / 0 | 11,246 | 63.67 | 17 |
| Unicode=true | StringJson (baseline) | 90.77 | 91.22 | 18.11 | 18.6 | 1 | 26,144 | 1.978 / 0 / 0 | 13,236 | 139.1 | 17 |
| Unicode=true | Utf8Json | 207.6 | 197.2 | 47.3 | 50.61 | 2.287 | 26,144 | 1.63 / 0 / 0 | 13,236 | 60.8 | 18 |
| Unicode=true | EncodeThenRead | 114.8 | 109.6 | 27.63 | 29.56 | 1.265 | 39,408 | 2.894 / 0 / 0 | 13,236 | 109.9 | 18 |
| Unicode=true | Reader | 167.5 | 159.9 | 30.06 | 32.16 | 1.845 | 19,336 | 0 / 0 / 0 | 13,236 | 75.37 | 18 |

### UTF-8 output paths

| Parameters | Variant | Mean (µs) | Median (µs) | Error (µs) | StdDev (µs) | Ratio | Allocated (B) | Gen0 / Gen1 / Gen2 | Payload (B) | MiB/s | Samples |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Unicode=false | StringThenEncode (baseline) | 39.82 | 38.84 | 4.653 | 4.778 | 1 | 34,104 | 2.63 / 0 / 0 | 11,246 | 269.3 | 17 |
| Unicode=false | SerializeToUtf8 | 34.94 | 33.79 | 4.62 | 4.744 | 0.8776 | 11,584 | 0.7911 / 0 / 0 | 11,246 | 306.9 | 17 |
| Unicode=false | Writer | 25.73 | 25.75 | 2.271 | 2.43 | 0.6461 | 42,256 | 3.193 / 0 / 0 | 11,246 | 416.8 | 18 |
| Unicode=true | StringThenEncode (baseline) | 53.09 | 52.95 | 3.469 | 3.712 | 1 | 37,688 | 2.788 / 0.2323 / 0 | 13,236 | 237.8 | 18 |
| Unicode=true | SerializeToUtf8 | 39.22 | 39.43 | 3.927 | 4.202 | 0.7387 | 13,576 | 0.947 / 0 / 0 | 13,236 | 321.9 | 18 |
| Unicode=true | Writer | 29.97 | 29.82 | 2.077 | 2.04 | 0.5646 | 44,248 | 3.425 / 0.1223 / 0 | 13,236 | 421.1 | 16 |

## Result interpretation

With the Unicode fixture, SerializeToUtf8 used 13,576 B per write versus 37,688 B for StringThenEncode, with means of 39.2 and 53.1 µs. Writer had the lowest write mean at 30.0 µs and the highest allocation at 44,248 B. The direct writer includes the growable buffer and the final owned-byte copy. The ASCII writes showed the same ordering for mean time and allocation.

The contiguous Reader allocated 19,336 B for a Unicode read versus 26,144 B for StringJson. It took 167.5 µs on average versus 90.8 µs. EncodeThenRead produced the largest read allocation at 39,408 B. Prepared UTF-8 reads had a higher observed mean than StringJson in both datasets, and several read cases were variable. These timings describe the tested entry points. The extra allocation of EncodeThenRead is a clearer signal of the explicit conversion than the ordering of the read means.

## CPU and memory considerations

Conversion uses CPU and may allocate another buffer. Owned writer output includes the cost of making a copy where the implementation needs one. Multibyte text changes bytes per row and may interact with escaping and parsing.

## Trade-offs

A direct reader or writer gives token and buffer control. It also makes the caller responsible for preserving the JSON schema and escaping policy. This fixture uses relaxed escaping for synthetic data. Apply the encoder required by the real output context.

## Common mistakes

Compare decoded values and output ownership as well as payload length. Evaluate any escaping policy with the actual consumer.

## When to use

Use a UTF-8 path when a transport already has UTF-8 bytes or expects them, and measure conversion when source data arrives as a string.

## When not to use

If all callers require strings, include the conversions at those boundaries before selecting an internal UTF-8 representation.

## Further reading

- [Benchmark catalog](../../../BENCHMARK_INDEX.md)

- [Utf8JsonReader usage](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/use-utf8jsonreader)
- [Character encoding in System.Text.Json](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/character-encoding)
