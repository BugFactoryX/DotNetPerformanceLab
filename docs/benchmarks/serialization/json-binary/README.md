# JSON and Protocol Buffers

## Problem statement

A format choice affects wire bytes, CPU, allocations and how users can inspect or evolve a message. Compare the two encodings on the same logical snapshot.

## Technical background

Protobuf encodes numbered fields under a schema. Text JSON carries property names with the values. Both adapters materialize the same CLR representation.

## Actual implementation

System.Text.Json and protobuf-net read and write identical CLR snapshots containing 16 or 512 rows. The Protobuf model uses explicit stable numeric tags. Integration tests check null and empty values, empty repeated collections, unknown-field tolerance and typed round trips. [Codec configuration](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Serialization/CodecConfiguration.cs) · [Codec tests](../../../../tests/DotNetPerformanceLab.CliTests/SerializationCodecTests.cs)

### Baseline implementation

The JSON baseline uses the generated System.Text.Json snapshot contract over a MemoryStream.

### Alternative implementations

protobuf-net uses a warmed explicit RuntimeTypeModel with numeric tags. Both writers return owned bytes. The two readers receive each format’s canonical payload.

| Message | Tags |
| --- | --- |
| Snapshot | 1 name, 2 note, 3 repeated groups |
| Group | 1 name, 2 repeated rows |
| Row | 1 ID, 2 label, 3 value |

## Benchmark methodology

JSON is the baseline in each direction and size. Writers return owned bytes from a MemoryStream. Readers start with each format’s canonical bytes and materialize the snapshot from a MemoryStream. Reused serializer metadata and the compiled Protobuf model are initialized in setup. Each MiB/s figure uses the row’s own format size. Use time or records per second to compare logical throughput across formats with different wire sizes. [Measurement methodology](../../../MEASUREMENT.md)

## Execution instructions

Use the repository root and the SDK pinned by the solution.

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo serialization.json-binary
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run serialization.json-binary --profile standard
```

Open the guide from the registered console menu or use the CLI `docs` command for the same ID. [Getting started](../../../GETTING_STARTED.md)

## Actual measured results

BenchmarkDotNet standard run `20261216T072722560Z-3854824c16094fb5bec51a4a456def61` completed at 2026-12-16 07:29:07 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, 11th Gen Intel Core i7-11800H, x64, 16 logical processors and 15.49 GiB visible RAM. SDK 10.0.405, .NET 10.0.16 and BenchmarkDotNet 0.15.8.

Source SHA-256 `47f9beca622aa836f8c8d48fe82d93295bc8583b984fc9d16c425269ea1900c6`. The evidence bundle is `artifacts/runs/20261216T072722560Z-3854824c16094fb5bec51a4a456def61/`. It includes the source manifest, normalized metrics, underlying BenchmarkDotNet exports and runner logs, and 14 file checksums.

Ratio divides the row mean by the baseline mean for the same operation and parameters. GC columns count collections per 1,000 operations. MiB/s divides this row’s payload bytes by elapsed seconds and 1,048,576. The allocation column reports managed bytes per operation.

Error is half the width of BenchmarkDotNet’s 99.9% confidence interval. [BenchmarkDotNet jobs](https://benchmarkdotnet.org/articles/configs/jobs.html)

Rows/s represents logical work per second and can be compared when payload sizes differ.

BenchmarkDotNet flagged 2 distribution warnings.

### Format serialization

| Parameters | Variant | Mean (µs) | Median (µs) | Error (µs) | StdDev (µs) | Ratio | Allocated (B) | Gen0 / Gen1 / Gen2 | Payload (B) | MiB/s | Rows/s | Samples |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | Json (baseline) | 5.03 | 5.05 | 0.683 | 0.7014 | 1 | 1,840 | 0.1284 / 0 / 0 | 857 | 162.5 | 3,180,876 | 17 |
| Size=16 | Protobuf | 2.209 | 2.176 | 0.2765 | 0.2959 | 0.4391 | 944 | 0.07345 / 0 / 0 | 410 | 177 | 7,244,333 | 18 |
| Size=512 | Json (baseline) | 152 | 146.4 | 39.11 | 41.85 | 1 | 68,080 | 4.891 / 0 / 0 | 22,770 | 142.9 | 3,369,302 | 18 |
| Size=512 | Protobuf | 56.35 | 55.56 | 8.001 | 8.216 | 0.3708 | 52,600 | 4.167 / 0.1984 / 0 | 11,138 | 188.5 | 9,085,993 | 17 |

### Format deserialization

| Parameters | Variant | Mean (µs) | Median (µs) | Error (µs) | StdDev (µs) | Ratio | Allocated (B) | Gen0 / Gen1 / Gen2 | Payload (B) | MiB/s | Rows/s | Samples |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | Json (baseline) | 6.569 | 6.307 | 0.7044 | 0.7537 | 1 | 2,736 | 0.2039 / 0 / 0 | 857 | 124.4 | 2,435,580 | 18 |
| Size=16 | Protobuf | 3.067 | 3.025 | 0.1913 | 0.2046 | 0.4669 | 1,848 | 0.1443 / 0 / 0 | 410 | 127.5 | 5,216,416 | 18 |
| Size=512 | Json (baseline) | 146.4 | 146.3 | 13.54 | 13.9 | 1 | 50,440 | 4 / 0.5 / 0 | 22,770 | 148.3 | 3,496,281 | 17 |
| Size=512 | Protobuf | 63.16 | 61.58 | 5.985 | 6.146 | 0.4313 | 40,216 | 3.002 / 0.2502 / 0 | 11,138 | 168.2 | 8,106,808 | 17 |

## Result interpretation

Protocol Buffers produced 410 B versus 857 B for the 16-row fixture, and 11,138 B versus 22,770 B at 512 rows. The larger payload was about 51.1% smaller. On that input, Protobuf took 56.4 µs to write and 63.2 µs to read, versus 152.0 and 146.4 µs for JSON. Protobuf allocated 52,600 B on the write path and 40,216 B on the read path, compared with 68,080 B and 50,440 B for JSON.

Rows per second accounts for the fact that both formats process the same logical records but different wire lengths. The warmed result includes creating a MemoryStream and returning owned bytes. The JSON context and compiled Protobuf model are already configured. These results describe the tested libraries and schema. Schema ownership and direct human inspection remain part of the format decision.

## CPU and memory considerations

Binary field tags avoid writing full property names and can reduce bytes to scan. Buffer ownership, varints, decoding and object materialization also contribute to elapsed time and managed allocation. Small wire size alone cannot establish faster processing.

## Trade-offs

Text JSON is directly inspectable and integrates with ordinary HTTP and tooling. Protobuf expects a known schema and tooling for inspection. Keep field numbers stable, reserve removed tags, and test rolling readers and writers. The tested older reader accepts an added optional field and preserves known values. Its CLR projection discards the unknown value, so a service that forwards messages would need an explicit preservation strategy. [Protocol Buffers schema evolution](https://protobuf.dev/programming-guides/proto3/#updating)

## Common mistakes

Use rows/s or per-document elapsed time for equivalent logical work. Use MiB/s and byte size to discuss the respective wire representations.

## When to use

Use a schema-governed binary contract when producer and consumer share its evolution rules and wire data volume matters.

## When not to use

For human-authored payloads or participants without the schema/tooling, measure the workflow costs before choosing a binary contract.

## Further reading

- [Benchmark catalog](../../../BENCHMARK_INDEX.md)

- [protobuf-net package](https://www.nuget.org/packages/protobuf-net/3.4.51)
- [Protocol Buffers schema evolution](https://protobuf.dev/programming-guides/proto3/#updating)
