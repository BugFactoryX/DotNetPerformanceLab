# Collection capacity and growth

## Problem statement

Measure whether a known final count justifies reserving capacity before building a List or Dictionary.

## Implementations

Each group has a default constructor followed by insertion as the baseline. Its presized counterpart passes the input length to the constructor and performs the same insertions. List preserves the input order. Dictionary uses the input index as the unique key and the same value at that index. [Workload](../../../../src/DotNetPerformanceLab.Workloads/Collections/CapacityWorkload.cs) · [Benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Collections/ListCapacityBenchmarks.cs)

## Benchmark methodology

Build one container from 16 or 4,100 integers. Both variants allocate a new container during the timed method and consume the same input prepared in setup. List and Dictionary have separate baselines. This measures the total impact of growth, with no resize instrumentation in the timed loop. The standard profile measures in a separate Release process and records managed allocation and GC counts through MemoryDiagnoser. [Equivalence tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/CapacityWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo collections.capacity
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run collections.capacity --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md). The CLI reports the artifact directory. See the [measurement guide](../../../MEASUREMENT.md) for the run profiles.

## Actual measured results

BenchmarkDotNet standard run `20261215T143918624Z-a937294bdb714f098c594856b539b9ed` ran on 2026-12-15 14:39:18–14:41:06 UTC. Environment was Ubuntu 24.04.5 LTS in Docker on WSL2, an Intel Core i7-11800H, 15.49 GiB visible RAM, SDK 10.0.405, runtime .NET 10.0.16, Release `net10.0` and BenchmarkDotNet 0.15.8.

Source SHA-256 `3f0eb5c515b3fc69258ce7aa39cc86fdbae9491a1ba9fb9fe4524727c468a524`. Each case used 6–9 warmups and 18 actual iterations, retaining 15–18 samples. See `artifacts/runs/20261215T143918624Z-a937294bdb714f098c594856b539b9ed/` for the manifest, full JSON, Markdown report, native observations and checksums.

Time and allocation are per reported operation. Error is the BenchmarkDotNet confidence interval half-width. Ratio divides Mean by the baseline Mean for the same parameters. GC columns count collections per 1,000 operations.

### List capacity

The reported unit is **list built**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | DefaultCapacity (baseline) | 175 | 174 | 55.58 | 59.47 | 1 | 216 | 0.01722 | 0 | 0 | 18 |
| Size=16 | Presized | 80.92 | 87.39 | 18.75 | 20.06 | 0.4625 | 120 | 0.009518 | 0 | 0 | 18 |
| Size=4100 | DefaultCapacity (baseline) | 12,870 | 11,860 | 3,041 | 3,122 | 1 | 65,840 | 5.18 | 0 | 0 | 17 |
| Size=4100 | Presized | 5,230 | 4,905 | 1,006 | 1,077 | 0.4063 | 16,456 | 1.282 | 0.05456 | 0 | 18 |

### Dictionary capacity

The reported unit is **dictionary built**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | DefaultCapacity (baseline) | 272.4 | 272.3 | 54.68 | 58.51 | 1 | 776 | 0.06183 | 0 | 0 | 18 |
| Size=16 | Presized | 167.9 | 163.5 | 20.54 | 19.22 | 0.6164 | 472 | 0.03734 | 0 | 0 | 15 |
| Size=4100 | DefaultCapacity (baseline) | 101,100 | 102,500 | 15,080 | 15,480 | 1 | 322,646 | 41.1 | 41.1 | 41.1 | 17 |
| Size=4100 | Presized | 33,750 | 34,100 | 3,919 | 4,025 | 0.334 | 97,352 | 7.659 | 1.231 | 0 | 17 |

## Result interpretation

At 4,100 items, default List construction took 12.87 µs and allocated 65,840 B. The presized List took 5.23 µs and allocated 16,456 B. Default Dictionary construction took 101.1 µs and allocated 322,646 B. The presized Dictionary took 33.75 µs and allocated 97,352 B. The allocation differences include intermediate backing storage during growth. BenchmarkDotNet flagged 1 case for possible multimodality in this session.

A capacity estimate can avoid intermediate backing stores and the work of copying or rehashing during growth. The advantage depends on the actual count and growth behavior.

## CPU and memory considerations

Managed bytes per operation include transient stores allocated during growth and the final container. The List capacity and the minimum effective Dictionary capacity can also be inspected after construction outside the timing path.

## Trade-offs

Presizing trades up-front storage for fewer growth steps. Requesting too much capacity spends memory before the caller knows it will use it.

## Common mistakes

Avoid using a bulk-copy constructor on only one side, changing `Add` semantics or guessing capacity from a different workload.

## When to use

Reserve capacity when the caller already knows a reliable count and builds a collection through incremental insertion.

## When not to use

Keep the default growth behavior when the final count is unknown or the estimate is usually much higher than actual occupancy.
