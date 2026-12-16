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

Measurement pending.

## Result interpretation

Interpretation pending.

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
