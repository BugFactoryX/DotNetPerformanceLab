# List versus HashSet membership

## Problem statement

Choose a collection for repeated ordinal membership queries over a fixed set of string keys. The workload distinguishes construction from querying an already materialized collection.

## Technical background and implementations

`List<string>.Contains` scans candidates in sequence. `HashSet<string>.Contains` hashes the query and checks candidates in its bucket. Both implementations answer the same ordinal membership predicate on identical input keys. The list preserves input order and duplicates. The experiment uses unique keys and checks membership independently of iteration order. [Workload](../../../../src/DotNetPerformanceLab.Workloads/Collections/MembershipWorkload.cs) · [Benchmark classes](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Collections)

## Benchmark methodology

| Group | Timed unit | Baseline and comparison |
| --- | --- | --- |
| Single lookup | One call against a built collection | List vs HashSet at 16, 1,024 and 65,536 keys. Each size has a middle-position hit and a miss with the same key prefix. |
| Repeated lookup | One lookup within a batch of 64 | List vs HashSet for 0%, 50% and 100% hits at each size. Both count hits from the same probe order. BenchmarkDotNet normalizes by 64 operations per invocation. |
| Collection construction | One collection from the existing key array | Build List vs HashSet at each size. Text generation precedes the timed region. |

Inputs are deterministic ordinal keys. Successful lookups use separate string instances, with equal contents, created in setup. MemoryDiagnoser tracks managed allocation and collections. Equivalence tests cover case sensitivity, duplicates and hit counts. [Tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/MembershipTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo collections.membership
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run collections.membership --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md). The CLI reports the artifact directory. The [measurement guide](../../../MEASUREMENT.md) describes the profiles and metric units.

## Actual measured results

BenchmarkDotNet standard run `20261215T134456254Z-5f410954902e411b9071f002f0dfa99a` on 2026-12-15 13:44:56 through 2026-12-15 13:50:31 UTC. The run used Release, Ubuntu 24.04.5 LTS in Docker on WSL2, an Intel Core i7-11800H, 15.49 GiB visible RAM, SDK 10.0.405, .NET 10.0.16 and BenchmarkDotNet 0.15.8.

Source SHA-256 `5247ed20f43309ed669619ef43c794091fb865e1b88e8d93782b6917c11504e4`. The run retained 11–18 samples per case after 6–9 warmups and 12–18 actual iterations. The artifact bundle is `artifacts/runs/20261215T134456254Z-5f410954902e411b9071f002f0dfa99a/`. Its `report.md` and `results.json` contain all metrics. The bundle also includes the manifest, native reports and checksums.

List is the baseline. Lookup means and allocation are per query, including in the batch. Build figures are per collection.

| Operation | Keys | Input | List mean (ns) | HashSet mean (ns) | HashSet/List | List B/op | HashSet B/op |
| --- | ---: | --- | ---: | ---: | ---: | ---: | ---: |
| Single lookup | 16 | Middle hit | 25.19 | 10.73 | 0.4258 | 0 | 0 |
| Single lookup | 16 | Miss | 47.76 | 5.576 | 0.1168 | 0 | 0 |
| Single lookup | 1,024 | Middle hit | 2,108 | 9.616 | 0.004562 | 0 | 0 |
| Single lookup | 1,024 | Miss | 2,958 | 14.12 | 0.004771 | 0 | 0 |
| Single lookup | 65,536 | Middle hit | 82,980 | 9.299 | 0.0001121 | 0 | 0 |
| Single lookup | 65,536 | Miss | 227,800 | 5.671 | 0.0000249 | 0 | 0 |
| Repeated lookup | 16 | 0% hits | 47.01 | 5.703 | 0.1213 | 0 | 0 |
| Repeated lookup | 16 | 50% hits | 37.33 | 8.145 | 0.2182 | 0 | 0 |
| Repeated lookup | 16 | 100% hits | 25.37 | 9.832 | 0.3876 | 0 | 0 |
| Repeated lookup | 1,024 | 0% hits | 2,984 | 8.04 | 0.002694 | 0 | 0 |
| Repeated lookup | 1,024 | 50% hits | 2,169 | 10.45 | 0.004817 | 0 | 0 |
| Repeated lookup | 1,024 | 100% hits | 1,640 | 12.68 | 0.007735 | 0 | 0 |
| Repeated lookup | 65,536 | 0% hits | 186,800 | 6.717 | 0.00003596 | 0 | 0 |
| Repeated lookup | 65,536 | 50% hits | 131,300 | 9.898 | 0.00007541 | 0 | 0 |
| Repeated lookup | 65,536 | 100% hits | 84,100 | 12.85 | 0.0001528 | 0 | 0 |
| Collection construction | 16 | Existing key array | 28.72 | 141.4 | 4.923 | 184 | 456 |
| Collection construction | 1,024 | Existing key array | 614 | 12,690 | 20.67 | 8,248 | 22,176 |
| Collection construction | 65,536 | Existing key array | 300,300 | 1,061,000 | 3.533 | 524,400 | 1,508,823 |

## Result interpretation

In this run, a middle hit among 16 keys took 25.19 ns with List and 10.73 ns with HashSet. At 65,536 keys, a miss took 227.8 µs with List and 5.671 ns with HashSet. Building from the key array at that size took 300.3 µs and 1,061 µs, respectively. Both lookup groups measured zero managed allocation per query.

At 65,536 keys, a model that divides the added build time by the saving on a single miss estimates about four queries to amortize the build if both choices start from the array. Substituting the per-query means from the 64-probe all-miss batch gives about five. The experiment times construction and queries separately. BenchmarkDotNet flagged possible multimodality in seven cases, and the processes ran at the available priority in one shared-host session.

The hypothesis is that scanning work grows with the position of a hit or the length of a miss, while the hash table pays hashing and indirection. A mean for a middle hit or fixed probe batch applies to that workload. Construction amortization depends on the number, order and hit rate of the later queries.

## CPU and memory considerations

Scan locality, key comparison work and hash quality affect CPU time. Construction bytes per operation measure allocation during construction while both variants share the existing string instances. Retained capacity depends on the collection's representation and lifetime.

## Trade-offs

A list supports order and duplicates and has a straightforward construction path. A hash set pays for keyed storage and setup while offering membership semantics. Concurrent mutation, custom comparers and duplicate-heavy input fall outside this workload.

## Common mistakes

Charging construction to only one lookup variant, moving successful queries to the front of the list, and using case-sensitive comparisons on only one side all change the question.

## When to use

Use the lookup results to reason about many queries on an existing collection. Include the build-cost group when the collection is short-lived or the query budget is small.

## When not to use

Choose based on required ordering, duplicate policy, concurrency or memory limits first when those constraints dominate. Measure the actual key distribution and lifetime for a consequential change.
