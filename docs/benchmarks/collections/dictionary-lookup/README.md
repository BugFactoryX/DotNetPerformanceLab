# Dictionary, FrozenDictionary and ImmutableDictionary

## Problem statement

Choose a representation for ordinal string-key lookup when the key set is built once and read repeatedly.

## Implementations

The `Dictionary<string, int>` baseline, `FrozenDictionary<string, int>` and `ImmutableDictionary<string, int>` use the same unique key/value pairs and `StringComparer.Ordinal`. A lookup returns the matched value or `null`. The batch returns the sum of matched values. The workload uses static snapshots, so updates and enumeration order are outside its output contract. [Workload](../../../../src/DotNetPerformanceLab.Workloads/Collections/DictionaryLookupWorkload.cs) · [Benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Collections/DictionaryLookupBenchmarks.cs)

## Benchmark methodology

Each group covers 16 and 4,096 deterministic keys in the form `key-{index:D8}` and values `index + 1`. Construction starts with the shared entry array and times each complete build. Single lookup uses a separate equal-content middle-key string or a missing key of the same form. Repeated lookup uses 64 permuted probes with 50% hits and reports time and allocation per probe. Both lookup groups build the three maps in setup. The standard profile measures in a separate Release process and records managed allocation and GC counts through MemoryDiagnoser. [Equivalence tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/DictionaryLookupWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo collections.dictionary-lookup
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run collections.dictionary-lookup --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md). The CLI reports the artifact directory. See the [measurement guide](../../../MEASUREMENT.md) for the run profiles.

## Actual measured results

BenchmarkDotNet standard run `20261215T143441234Z-ca6e77ef7ebb4104bef262020afd8941` ran on 2026-12-15 14:34:41–14:39:18 UTC. Environment was Ubuntu 24.04.5 LTS in Docker on WSL2, an Intel Core i7-11800H, 15.49 GiB visible RAM, SDK 10.0.405, runtime .NET 10.0.16, Release `net10.0` and BenchmarkDotNet 0.15.8.

Source SHA-256 `3f0eb5c515b3fc69258ce7aa39cc86fdbae9491a1ba9fb9fe4524727c468a524`. Each case used 6–9 warmups and 18 actual iterations, retaining 15–18 samples. See `artifacts/runs/20261215T143441234Z-ca6e77ef7ebb4104bef262020afd8941/` for the manifest, full JSON, Markdown report, native observations and checksums.

Time and allocation are per reported operation. Error is the BenchmarkDotNet confidence interval half-width. Ratio divides Mean by the baseline Mean for the same parameters. GC columns count collections per 1,000 operations.

### Dictionary construction

Operation unit is one dictionary built.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | Dictionary (baseline) | 475.7 | 440.9 | 110 | 117.7 | 1 | 608 | 0.04689 | 0 | 0 | 18 |
| Size=16 | Frozen | 3,021 | 2,909 | 499.7 | 534.7 | 6.351 | 3,192 | 0.244 | 0 | 0 | 18 |
| Size=16 | Immutable | 1,425 | 1,426 | 209.4 | 215 | 2.996 | 1,168 | 0.08921 | 0 | 0 | 17 |
| Size=4096 | Dictionary (baseline) | 263,000 | 249,400 | 77,940 | 83,400 | 1 | 136,252 | 37.01 | 37.01 | 37.01 | 18 |
| Size=4096 | Frozen | 1,701,000 | 1,706,000 | 196,600 | 201,900 | 6.469 | 822,531 | 88.24 | 88.24 | 88.24 | 17 |
| Size=4096 | Immutable | 2,171,000 | 2,141,000 | 197,700 | 194,200 | 8.255 | 262,288 | 20.83 | 0 | 0 | 16 |

### Dictionary lookup

Operation unit is one lookup.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16, Hit=False | Dictionary (baseline) | 15.61 | 14.21 | 4.597 | 4.919 | 1 | 0 | 0 | 0 | 0 | 18 |
| Size=16, Hit=False | Frozen | 11.03 | 10.75 | 3.058 | 2.861 | 0.7068 | 0 | 0 | 0 | 0 | 15 |
| Size=16, Hit=False | Immutable | 23.03 | 22.94 | 5.074 | 5.429 | 1.476 | 0 | 0 | 0 | 0 | 18 |
| Size=16, Hit=True | Dictionary (baseline) | 15.37 | 15.59 | 1.376 | 1.413 | 1 | 0 | 0 | 0 | 0 | 17 |
| Size=16, Hit=True | Frozen | 25.84 | 25.93 | 3.917 | 4.191 | 1.682 | 0 | 0 | 0 | 0 | 18 |
| Size=16, Hit=True | Immutable | 14.69 | 14.65 | 1.322 | 1.414 | 0.9561 | 0 | 0 | 0 | 0 | 18 |
| Size=4096, Hit=False | Dictionary (baseline) | 7.603 | 7.607 | 0.9806 | 1.007 | 1 | 0 | 0 | 0 | 0 | 17 |
| Size=4096, Hit=False | Frozen | 9.742 | 8.884 | 2.905 | 3.108 | 1.281 | 0 | 0 | 0 | 0 | 18 |
| Size=4096, Hit=False | Immutable | 17.9 | 18 | 1.552 | 1.524 | 2.354 | 0 | 0 | 0 | 0 | 16 |
| Size=4096, Hit=True | Dictionary (baseline) | 13.5 | 13.43 | 0.6543 | 0.6426 | 1 | 0 | 0 | 0 | 0 | 16 |
| Size=4096, Hit=True | Frozen | 7.789 | 7.706 | 0.5753 | 0.6155 | 0.577 | 0 | 0 | 0 | 0 | 18 |
| Size=4096, Hit=True | Immutable | 20.52 | 20.63 | 0.9338 | 0.9992 | 1.52 | 0 | 0 | 0 | 0 | 18 |

### Dictionary batch

Operation unit is one lookup in a batch of 64.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | Dictionary (baseline) | 10.18 | 10.19 | 1.731 | 1.778 | 1 | 0 | 0 | 0 | 0 | 17 |
| Size=16 | Frozen | 8.995 | 8.684 | 2.152 | 2.302 | 0.8832 | 0 | 0 | 0 | 0 | 18 |
| Size=16 | Immutable | 13.7 | 13.46 | 1.411 | 1.449 | 1.345 | 0 | 0 | 0 | 0 | 17 |
| Size=4096 | Dictionary (baseline) | 9.308 | 9.145 | 0.6749 | 0.6931 | 1 | 0 | 0 | 0 | 0 | 17 |
| Size=4096 | Frozen | 6.597 | 6.506 | 0.7052 | 0.7546 | 0.7087 | 0 | 0 | 0 | 0 | 18 |
| Size=4096 | Immutable | 25.97 | 25.08 | 3.565 | 3.815 | 2.79 | 0 | 0 | 0 | 0 | 18 |

## Result interpretation

At 4,096 keys, build means were 263 µs for Dictionary, 1.701 ms for FrozenDictionary and 2.171 ms for ImmutableDictionary. Their managed allocations were 136,252 B, 822,531 B and 262,288 B per build. In the mixed batch the corresponding costs were 9.308 ns, 6.597 ns and 25.97 ns per probe. Dividing the extra FrozenDictionary build time by its per-probe saving gives roughly half a million probes for this fixture when both choices start from the entry array. The estimate combines independently measured construction and query means and depends on the workload. BenchmarkDotNet flagged three cases for minimum iteration time and four for possible multimodality.

Frozen lookup specializes for a fixed key set and pays construction work up front. The useful break-even point depends on the lookup distribution, key type and map lifetime.

## CPU and memory considerations

Building a frozen snapshot can include temporary structures. `MemoryDiagnoser` records bytes allocated per build and per prebuilt lookup. The live memory after construction depends on representation and lifetime. [FrozenDictionary](https://learn.microsoft.com/en-us/dotnet/api/system.collections.frozen.frozendictionary-2?view=net-10.0)

## Trade-offs

A mutable dictionary supports updates. FrozenDictionary is optimized for a read-heavy snapshot. ImmutableDictionary supports persistent updates and structural sharing, whose value may justify different read and build costs.

## Common mistakes

Charging construction to the lookup or choosing different equality comparers changes the comparison.

## When to use

Consider FrozenDictionary when loading a stable mapping once, then serving frequent lookups. Include construction cost when estimating the total cost of the snapshot.

## When not to use

Use an update-friendly representation for frequent writes or short-lived one-off mappings. Measure persistent updates separately when they drive the decision.
