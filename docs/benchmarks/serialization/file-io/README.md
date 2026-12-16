# Sequential file and stream I/O

## Problem statement

Sequential file APIs trade allocation and buffering for convenience. Compare the real filesystem paths for complete reads and writes at bounded sizes.

## Technical background

Sequential file reads can use the operating system’s page cache. Stream buffers, decomposed read or write calls and UTF-8 decoding add costs inside the application.

## Actual implementation

An isolated temp directory holds a deterministic ASCII input and a separate output. ReadAllText, ReadAllBytes, FileStream, BufferedStream, StreamReader and the asynchronous FileStream path consume all data and compute the same count and sum. Writes use identical bytes with whole-file, chunked, buffered or asynchronous APIs. Cleanup verifies and deletes owned files and the empty directory. [File workload](../../../../src/DotNetPerformanceLab.Workloads/Serialization/FileProcessingWorkload.cs) · [File fixture](../../../../src/DotNetPerformanceLab.Workloads/Serialization/FileFixture.cs)

### Baseline implementation

ReadAllBytes consumes the input and participates in the shared checksum. WriteAllBytes writes the same payload and closes the file.

### Alternative implementations

The other routes use complete text, FileStream, BufferedStream, StreamReader or true asynchronous FileStream reads and writes.

## Benchmark methodology

ReadAllBytes and WriteAllBytes are the direction-specific baselines. File sizes are 4 KiB and 1 MiB. FileStream uses 4 or 64 KiB for the stream buffer and the caller's chunk size. BufferedStream controls buffering over an unbuffered FileStream and uses 1 KiB caller chunks. StreamReader consumes character chunks at the selected size. Whole-file APIs repeat as controls at both settings because they accept no buffer parameter. The standard job runs one operation per BenchmarkDotNet Monitoring iteration with six warmups and fifteen measurements, bounding actual filesystem writes. The input is prepared and repeatedly accessed, so this is a cached filesystem study. Writes close the stream under ordinary OS caching semantics with final writeback scheduled by the OS. ETAP 6 explicitly authorizes real filesystem operations inside this workload’s timed boundary and private fixture directory. [Measurement methodology](../../../MEASUREMENT.md) · [FileStream buffer size](https://learn.microsoft.com/en-us/dotnet/api/system.io.filestreamoptions.buffersize?view=net-10.0)

## Execution instructions

Use the repository root and the SDK pinned by the solution.

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo serialization.file-io
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run serialization.file-io --profile standard
```

Open the guide from the registered console menu or use the CLI `docs` command for the same ID. [Getting started](../../../GETTING_STARTED.md)

## Actual measured results

BenchmarkDotNet standard run `20261216T072647593Z-ec886227609744c9b583bd7527f16eed` completed at 2026-12-16 07:27:22 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, 11th Gen Intel Core i7-11800H, x64, 16 logical processors and 15.49 GiB visible RAM. SDK 10.0.405, .NET 10.0.16 and BenchmarkDotNet 0.15.8.

Source SHA-256 `47f9beca622aa836f8c8d48fe82d93295bc8583b984fc9d16c425269ea1900c6`. The evidence bundle is `artifacts/runs/20261216T072647593Z-ec886227609744c9b583bd7527f16eed/`. It includes the source manifest, normalized metrics, underlying BenchmarkDotNet exports and runner logs, and 14 file checksums.

Ratio divides the row mean by the baseline mean for the same operation and parameters. GC columns count collections per 1,000 operations. MiB/s divides this row’s payload bytes by elapsed seconds and 1,048,576. The allocation column reports managed bytes per operation.

Error is half the width of BenchmarkDotNet’s 99.9% confidence interval. [BenchmarkDotNet jobs](https://benchmarkdotnet.org/articles/configs/jobs.html)

Each actual sample contains one operation. BenchmarkDotNet Monitoring reports many iterations shorter than its usual recommended duration. Use the spread and repeated controls when comparing close rows.

### Sequential file reading

| Parameters | Variant | Mean (µs) | Median (µs) | Error (µs) | StdDev (µs) | Ratio | Allocated (B) | Gen0 / Gen1 / Gen2 | Payload (B) | MiB/s | Samples |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| FileBytes=4096, BufferBytes=4096 | ReadAllBytes (baseline) | 49.07 | 44.04 | 17.57 | 16.43 | 1 | 4,408 | 0 / 0 / 0 | 4,096 | 79.61 | 15 |
| FileBytes=4096, BufferBytes=4096 | ReadAllText | 64.1 | 57.53 | 23.89 | 22.34 | 1.306 | 24,552 | 0 / 0 / 0 | 4,096 | 60.94 | 15 |
| FileBytes=4096, BufferBytes=4096 | FileStream | 51.71 | 50.04 | 11.57 | 10.82 | 1.054 | 4,576 | 0 / 0 / 0 | 4,096 | 75.54 | 15 |
| FileBytes=4096, BufferBytes=4096 | BufferedStream | 67.07 | 58.56 | 22.36 | 20.92 | 1.367 | 5,616 | 0 / 0 / 0 | 4,096 | 58.24 | 15 |
| FileBytes=4096, BufferBytes=4096 | StreamReader | 63.26 | 66.63 | 24.07 | 22.51 | 1.289 | 21,168 | 0 / 0 / 0 | 4,096 | 61.74 | 15 |
| FileBytes=4096, BufferBytes=4096 | FileStreamAsync | 186.1 | 162 | 116.2 | 108.7 | 3.793 | 5,032 | 0 / 0 / 0 | 4,096 | 20.99 | 15 |
| FileBytes=4096, BufferBytes=65536 | ReadAllBytes (baseline) | 61.13 | 53.35 | 27.19 | 25.43 | 1 | 4,408 | 0 / 0 / 0 | 4,096 | 63.91 | 15 |
| FileBytes=4096, BufferBytes=65536 | ReadAllText | 66.88 | 62.08 | 18.06 | 16.89 | 1.094 | 24,552 | 0 / 0 / 0 | 4,096 | 58.41 | 15 |
| FileBytes=4096, BufferBytes=65536 | FileStream | 64.65 | 66.53 | 18.58 | 17.38 | 1.058 | 66,016 | 0 / 0 / 0 | 4,096 | 60.42 | 15 |
| FileBytes=4096, BufferBytes=65536 | BufferedStream | 108.2 | 98.73 | 47.64 | 44.57 | 1.77 | 67,056 | 0 / 0 / 0 | 4,096 | 36.1 | 15 |
| FileBytes=4096, BufferBytes=65536 | StreamReader | 83.53 | 78.27 | 46.93 | 43.9 | 1.367 | 328,368 | 0 / 0 / 0 | 4,096 | 46.76 | 15 |
| FileBytes=4096, BufferBytes=65536 | FileStreamAsync | 244.7 | 197.2 | 140.6 | 131.5 | 4.002 | 66,472 | 0 / 0 / 0 | 4,096 | 15.97 | 15 |
| FileBytes=1048576, BufferBytes=4096 | ReadAllBytes (baseline) | 914.8 | 770.6 | 396.1 | 370.5 | 1 | 1,048,888 | 0 / 0 / 0 | 1,048,576 | 1,093 | 15 |
| FileBytes=1048576, BufferBytes=4096 | ReadAllText | 2,611 | 2,421 | 755 | 706.2 | 2.854 | 4,227,208 | 0 / 0 / 0 | 1,048,576 | 382.9 | 15 |
| FileBytes=1048576, BufferBytes=4096 | FileStream | 2,058 | 2,015 | 273.5 | 255.8 | 2.249 | 4,576 | 0 / 0 / 0 | 1,048,576 | 486 | 15 |
| FileBytes=1048576, BufferBytes=4096 | BufferedStream | 5,325 | 5,112 | 650 | 608 | 5.821 | 5,616 | 0 / 0 / 0 | 1,048,576 | 187.8 | 15 |
| FileBytes=1048576, BufferBytes=4096 | StreamReader | 1,868 | 1,876 | 103.4 | 96.68 | 2.042 | 21,168 | 0 / 0 / 0 | 1,048,576 | 535.2 | 15 |
| FileBytes=1048576, BufferBytes=4096 | FileStreamAsync | 2,556 | 2,549 | 255.4 | 238.9 | 2.794 | 5,032 | 0 / 0 / 0 | 1,048,576 | 391.2 | 15 |
| FileBytes=1048576, BufferBytes=65536 | ReadAllBytes (baseline) | 889.1 | 881 | 92.55 | 86.57 | 1 | 1,048,888 | 0 / 0 / 0 | 1,048,576 | 1,125 | 15 |
| FileBytes=1048576, BufferBytes=65536 | ReadAllText | 2,773 | 2,583 | 735.3 | 687.8 | 3.119 | 4,227,208 | 0 / 0 / 0 | 1,048,576 | 360.6 | 15 |
| FileBytes=1048576, BufferBytes=65536 | FileStream | 747.8 | 740.3 | 76.08 | 71.17 | 0.8411 | 66,016 | 0 / 0 / 0 | 1,048,576 | 1,337 | 15 |
| FileBytes=1048576, BufferBytes=65536 | BufferedStream | 5,921 | 5,839 | 769.1 | 719.4 | 6.66 | 67,056 | 0 / 0 / 0 | 1,048,576 | 168.9 | 15 |
| FileBytes=1048576, BufferBytes=65536 | StreamReader | 1,024 | 903.5 | 399.3 | 373.5 | 1.151 | 328,368 | 0 / 0 / 0 | 1,048,576 | 976.9 | 15 |
| FileBytes=1048576, BufferBytes=65536 | FileStreamAsync | 1,232 | 1,178 | 240.8 | 225.3 | 1.386 | 66,472 | 0 / 0 / 0 | 1,048,576 | 811.4 | 15 |

### Sequential file writing

| Parameters | Variant | Mean (µs) | Median (µs) | Error (µs) | StdDev (µs) | Ratio | Allocated (B) | Gen0 / Gen1 / Gen2 | Payload (B) | MiB/s | Samples |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| FileBytes=4096, BufferBytes=4096 | WriteAllBytes (baseline) | 67.14 | 62.66 | 13.05 | 12.21 | 1 | 288 | 0 / 0 / 0 | 4,096 | 58.18 | 15 |
| FileBytes=4096, BufferBytes=4096 | FileStream | 68.7 | 62.72 | 12.32 | 11.52 | 1.023 | 456 | 0 / 0 / 0 | 4,096 | 56.86 | 15 |
| FileBytes=4096, BufferBytes=4096 | BufferedStream | 69.98 | 66.28 | 12.27 | 11.48 | 1.042 | 4,568 | 0 / 0 / 0 | 4,096 | 55.82 | 15 |
| FileBytes=4096, BufferBytes=4096 | FileStreamAsync | 170.7 | 149.2 | 64.54 | 60.37 | 2.542 | 856 | 0 / 0 / 0 | 4,096 | 22.88 | 15 |
| FileBytes=4096, BufferBytes=65536 | WriteAllBytes (baseline) | 86.38 | 80.99 | 20.87 | 19.53 | 1 | 288 | 0 / 0 / 0 | 4,096 | 45.22 | 15 |
| FileBytes=4096, BufferBytes=65536 | FileStream | 73.74 | 70.35 | 22.88 | 21.4 | 0.8537 | 66,016 | 0 / 0 / 0 | 4,096 | 52.97 | 15 |
| FileBytes=4096, BufferBytes=65536 | BufferedStream | 100.6 | 101.7 | 42.45 | 39.71 | 1.164 | 66,008 | 0 / 0 / 0 | 4,096 | 38.85 | 15 |
| FileBytes=4096, BufferBytes=65536 | FileStreamAsync | 293.6 | 210 | 313.9 | 293.6 | 3.399 | 66,800 | 0 / 0 / 0 | 4,096 | 13.31 | 15 |
| FileBytes=1048576, BufferBytes=4096 | WriteAllBytes (baseline) | 795.4 | 661.1 | 341.9 | 319.8 | 1 | 288 | 0 / 0 / 0 | 1,048,576 | 1,257 | 15 |
| FileBytes=1048576, BufferBytes=4096 | FileStream | 1,088 | 979.5 | 318.6 | 298 | 1.368 | 456 | 0 / 0 / 0 | 1,048,576 | 918.9 | 15 |
| FileBytes=1048576, BufferBytes=4096 | BufferedStream | 1,487 | 1,139 | 904.8 | 846.3 | 1.869 | 4,568 | 0 / 0 / 0 | 1,048,576 | 672.6 | 15 |
| FileBytes=1048576, BufferBytes=4096 | FileStreamAsync | 1,646 | 1,653 | 177.1 | 165.7 | 2.07 | 856 | 0 / 0 / 0 | 1,048,576 | 607.4 | 15 |
| FileBytes=1048576, BufferBytes=65536 | WriteAllBytes (baseline) | 433.4 | 420.6 | 56.45 | 52.81 | 1 | 288 | 0 / 0 / 0 | 1,048,576 | 2,307 | 15 |
| FileBytes=1048576, BufferBytes=65536 | FileStream | 547.6 | 450.9 | 203.6 | 190.5 | 1.263 | 456 | 0 / 0 / 0 | 1,048,576 | 1,826 | 15 |
| FileBytes=1048576, BufferBytes=65536 | BufferedStream | 760.5 | 613 | 566.5 | 529.9 | 1.754 | 66,008 | 0 / 0 / 0 | 1,048,576 | 1,315 | 15 |
| FileBytes=1048576, BufferBytes=65536 | FileStreamAsync | 808.9 | 743.4 | 200.4 | 187.4 | 1.866 | 856 | 0 / 0 / 0 | 1,048,576 | 1,236 | 15 |

## Result interpretation

At 1 MiB and the 64 KiB setting, FileStream read and summed the payload in 747.8 µs with 66,016 B allocated. ReadAllBytes took 889.1 µs and allocated 1,048,888 B. The 4 KiB FileStream buffer used 4,576 B per read and had a higher mean of 2.06 ms. The caller chunk size and stream buffering change together in this comparison.

WriteAllBytes at the 64 KiB setting took 433.4 µs for 1 MiB, or about 2,307 MiB/s under OS write caching. BufferedStream took 760.5 µs and asynchronous FileStream took 808.9 µs in the same grid cell. Small-file overhead and the latency of a sequential call matter to this fixture. The repeated whole-file baseline varied across buffer settings even though it runs the same method. Use the fixed 15-sample spread and repeated controls when comparing close means.

## CPU and memory considerations

Read cases include the equivalent checksum scan. StreamReader and ReadAllText also decode an ASCII subset of UTF-8. Whole-file APIs can allocate at file scale. Chunks limit user-space scratch memory. A single async operation may include continuation and scheduling costs even though async can free a caller during a wait.

## Trade-offs

Bulk APIs minimize call-site code. Incremental APIs allow sized buffers and async orchestration. Cache, filesystem, mount, IO scheduler and concurrency all matter to absolute throughput.

## Common mistakes

Treat throughput as repeated cached filesystem throughput. Benchmark durable writes or cold physical storage with an explicit target and a separate procedure.

## When to use

Use the results for repeated sequential I/O patterns with a similar cache and data size. Check latency and allocation as well as bytes per second.

## When not to use

For physical cold-storage, durable-flush or concurrent-service requirements, measure those contracts on the target filesystem.

## Further reading

- [Benchmark catalog](../../../BENCHMARK_INDEX.md)

- [FileStream documentation](https://learn.microsoft.com/dotnet/api/system.io.filestream)
- [Memory-backed JSON streaming benchmark](../streaming/README.md)
