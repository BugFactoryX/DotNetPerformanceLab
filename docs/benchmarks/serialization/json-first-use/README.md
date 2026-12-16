# First use of JSON serializers

## Problem statement

Steady-state iterations can hide first access to serializer metadata and JIT compilation. A command-line tool or worker may pay most of that cost on its first document.

## Technical background

Runtime metadata discovery, context initialization and first serializer JIT can contribute to one request. A fresh process prevents warmed serializer state from leaking across samples.

## Actual implementation

The package-free JSON probe performs one serialization or deserialization with reflection or generated metadata and checks the resulting canonical SHA-256. A separate publish check uses the generated-only probe build with trimming enabled in both self-contained JIT and Native AOT modes. Reflection is deliberately disabled in those builds. [JSON probe](../../../../benchmarks/DotNetPerformanceLab.JsonProbe/JsonProbeRun.cs) · [Process measurement and publish verification](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Serialization/JsonProcessMeasurement.cs)

### Baseline implementation

The reflection child configures System.Text.Json at its first measured serializer call.

### Alternative implementations

The generated child uses LabJsonContext from the first call. The same generated contract runs separately in each supported publish flavor.

## Benchmark methodology

Reflection is the baseline within each size and direction. Twelve fresh Release children per case execute a single operation. Inputs are loaded or constructed before the clock. The elapsed interval includes the serializer adapter’s first call, including option/context access and serializer JIT. Process launch, runtime bootstrap, the shared reflection capability check, fixture preparation and final SHA validation are outside that interval. Explicit per-thread allocation and process collection counters replace MemoryDiagnoser for this single-operation protocol. Publish checks report observed compatibility separately. [Measurement methodology](../../../MEASUREMENT.md)

## Execution instructions

Use the repository root and the SDK pinned by the solution.

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo serialization.json-first-use
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run serialization.json-first-use --profile standard
```

Open the guide from the registered console menu or use the CLI `docs` command for the same ID. [Getting started](../../../GETTING_STARTED.md)

## Actual measured results

Standalone process standard run `20261216T071141822Z-3222247db42a4d088c27504dcd5c2a33` completed at 2026-12-16 07:13:28 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, 11th Gen Intel Core i7-11800H, x64, 16 logical processors and 15.49 GiB visible RAM. SDK 10.0.405, .NET 10.0.16.

Source SHA-256 `47f9beca622aa836f8c8d48fe82d93295bc8583b984fc9d16c425269ea1900c6`. The evidence bundle is `artifacts/runs/20261216T071141822Z-3222247db42a4d088c27504dcd5c2a33/`. It includes the source manifest, normalized metrics, underlying child observations and publication checks, and 13 file checksums.

Ratio divides the row mean by the baseline mean for the same operation and parameters. GC columns count collections per 1,000 operations. MiB/s divides this row’s payload bytes by elapsed seconds and 1,048,576. The allocation column reports managed bytes per operation.

Error is unavailable for this standalone process protocol. The sample standard deviation describes the spread of twelve independent launches. Throughput expresses payload size divided by the first operation’s time.

### First JSON serialization

| Parameters | Variant | Mean (µs) | Median (µs) | Error (µs) | StdDev (µs) | Ratio | Allocated (B) | Gen0 / Gen1 / Gen2 | Payload (B) | MiB/s | Samples |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | Reflection (baseline) | 58,030 | 59,970 | — | 9,886 | 1 | 157,001 | 0 / 0 / 0 | 857 | 0.01408 | 12 |
| Size=16 | Generated | 32,280 | 31,550 | — | 8,748 | 0.5563 | 46,304 | 0 / 0 / 0 | 857 | 0.02532 | 12 |
| Size=512 | Reflection (baseline) | 43,320 | 41,540 | — | 11,230 | 1 | 209,003 | 0 / 0 / 0 | 22,770 | 0.5013 | 12 |
| Size=512 | Generated | 24,170 | 22,240 | — | 9,463 | 0.5579 | 100,492 | 0 / 0 / 0 | 22,770 | 0.8985 | 12 |

### First JSON deserialization

| Parameters | Variant | Mean (µs) | Median (µs) | Error (µs) | StdDev (µs) | Ratio | Allocated (B) | Gen0 / Gen1 / Gen2 | Payload (B) | MiB/s | Samples |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | Reflection (baseline) | 48,550 | 47,000 | — | 9,460 | 1 | 141,912 | 0 / 0 / 0 | 857 | 0.01683 | 12 |
| Size=16 | Generated | 23,670 | 23,830 | — | 5,593 | 0.4875 | 38,352 | 0 / 0 / 0 | 857 | 0.03453 | 12 |
| Size=512 | Reflection (baseline) | 61,420 | 62,080 | — | 16,080 | 1 | 189,035 | 0 / 0 / 0 | 22,770 | 0.3536 | 12 |
| Size=512 | Generated | 33,070 | 30,970 | — | 10,950 | 0.5384 | 84,620 | 0 / 0 / 0 | 22,770 | 0.6567 | 12 |

### Trimmed and Native AOT compatibility

Both self-contained publications passed on `linux-x64` using the canonical 857-byte fixture. Generated serialization and deserialization each reproduced the reference SHA-256. The publish logs have no IL trimming or AOT warnings.

| Publish mode | Generated serialization | Generated deserialization | Reflection path | Dynamic code supported |
| --- | --- | --- | --- | --- |
| Trimmed | PASS | PASS | NOT SUPPORTED by build policy | Yes |
| NativeAot | PASS | PASS | NOT SUPPORTED by build policy | No |

## Result interpretation

Generated metadata reduced the observed first-use mean and managed allocation in all four size/direction pairs. At 16 rows, first serialization changed from 58.03 to 32.28 ms and first deserialization changed from 48.55 to 23.67 ms. First deserialization allocated 141,912 B with reflection and 38,352 B with generation. The 512-row generated modes showed the same direction of change. Their timing distributions are wide, so the observed ordering of the two graph sizes does not establish a size trend.

The trim and Native AOT checks executed both generated directions and matched the reference bytes with reflection disabled. They establish compatibility for the tested snapshot and Linux build configuration. The recorded publish checks are single probes and support a compatibility claim.

## CPU and memory considerations

The first operation can trigger JIT and metadata initialization. The process samples measure elapsed time and thread-managed allocations. They do not measure processor time for a single call.

## Trade-offs

A trim-safe application can use explicitly generated contracts. The compatibility build supports the tested snapshot and paths. Its status cannot certify arbitrary type graphs or third-party converters.

## Common mistakes

Use the child’s timed interval as a first-call observation. A process launch-to-readiness test has a wider boundary.

## When to use

Consult first-use evidence for short-lived tools, first requests and deployment policy. Combine it with the warmed run when a worker lives much longer than its initialization.

## When not to use

For executable readiness or application startup latency, measure from the parent’s process launch through a readiness signal.

## Further reading

- [Benchmark catalog](../../../BENCHMARK_INDEX.md)

- [Reflection versus source generation](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/reflection-vs-source-generation)
- [Warmed source-generation benchmark](../source-generation/README.md)
