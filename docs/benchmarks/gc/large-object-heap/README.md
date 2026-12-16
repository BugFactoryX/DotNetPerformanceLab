# Large object heap and buffer reuse

## Problem statement

How do array size and reuse affect managed allocation, collection frequency and processing time near the large-object threshold?

## Technical background

The CLR counts the whole object toward the large-object threshold. Touching the entire payload makes memory access part of each operation.

## Implementations

`AllocateRepeatedly` creates a fresh array on each pass. `Reuse` uses the same array over all passes and invocations. Each pass fills the full payload with the marker `13 + pass`. The two variants compute the same checksum from the length and the first and last bytes. [Workload](../../../../src/DotNetPerformanceLab.Workloads/Memory/BufferPoolWorkload.cs) · [Large object buffers benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/GarbageCollection/LargeObjectHeapBenchmarks.cs)

## Benchmark methodology

`AllocateRepeatedly` is the baseline. Each invocation performs eight passes, reported per buffer pass. Payloads are 4,096, 84,960, 85,008 and 131,072 bytes. Bounded setup allocates a single sample and logs its generation immediately. Array headers and alignment count toward the large-object threshold. The measurement distinguishes new allocations, an immediate placement probe and the array retained during reuse. The standard Release jobs run out of process. MemoryDiagnoser reports managed bytes and collection counts. Runtime settings appear in the child process log. [Equivalence and lifecycle tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/GarbageCollectionWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo gc.large-object-heap
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run gc.large-object-heap --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md). The CLI reports the artifact directory. [Measurement guide](../../../MEASUREMENT.md) · [Benchmark catalog](../../../BENCHMARK_INDEX.md)

## Actual measured results

BenchmarkDotNet standard run `20261215T154757464Z-49e059344dfc498d9b140f759544ccca` ran on 2026-12-15 15:47:57–15:49:54 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, an 11th Gen Intel(R) Core(TM) i7-11800H @ 2.30GHz, 15.49 GiB visible RAM, SDK 10.0.405, runtime .NET 10.0.16, Release `net10.0` and BenchmarkDotNet 0.15.8.

Source SHA-256 `b062256aec4f9abd3421f5f231d5fdcc08781bc9d80e56cc39aa837971999624`. Each case used 6–9 warmups and 18 actual iterations, retaining 15–18 samples. See `artifacts/runs/20261215T154757464Z-49e059344dfc498d9b140f759544ccca/` for the manifest, complete JSON, Markdown report, native observations and checksums.

The generated processes logged **Workstation GC** with 16 logical processors, worker min/max 16/32767, I/O min/max 1/1000 and Interactive latency mode. Worker bounds are the configured thread-pool limits. The workload's concurrency is described above.

Time and allocation are per reported operation. Error is the BenchmarkDotNet confidence interval half-width. Ratio divides Mean by the baseline Mean for the same parameters. GC columns count collections per 1,000 operations. Throughput divides completed units by Mean in seconds.

### Large object buffers

The reported operation is **buffer processed**. Throughput is in **buffer passes per second**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | Throughput/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| BufferBytes=4096 | AllocateRepeatedly (baseline) | 495.9 | 486.4 | 47.84 | 46.98 | 1 | 4,120 | 0.3278 | 0 | 0 | 2,016,000 | 16 |
| BufferBytes=4096 | Reuse | 59.03 | 59.19 | 3.189 | 2.983 | 0.119 | 0 | 0 | 0 | 0 | 16,940,000 | 15 |
| BufferBytes=84960 | AllocateRepeatedly (baseline) | 20,470 | 21,130 | 4,882 | 5,013 | 1 | 84,984 | 6.687 | 0 | 0 | 48,850 | 17 |
| BufferBytes=84960 | Reuse | 2,598 | 2,585 | 390.3 | 417.6 | 0.1269 | 0 | 0 | 0 | 0 | 384,900 | 18 |
| BufferBytes=85008 | AllocateRepeatedly (baseline) | 97,730 | 101,700 | 22,250 | 23,810 | 1 | 85,041 | 26.98 | 26.98 | 26.98 | 10,230 | 18 |
| BufferBytes=85008 | Reuse | 2,289 | 2,093 | 412.3 | 441.1 | 0.02342 | 0 | 0 | 0 | 0 | 436,800 | 18 |
| BufferBytes=131072 | AllocateRepeatedly (baseline) | 51,090 | 49,930 | 8,794 | 9,031 | 1 | 131,110 | 41.57 | 41.57 | 41.57 | 19,570 | 17 |
| BufferBytes=131072 | Reuse | 2,836 | 2,753 | 176.6 | 189 | 0.05552 | 0 | 0 | 0 | 0 | 352,600 | 18 |

## Result interpretation

The immediate generation probes observed 4,096 B → Gen 0, 84,960 B → Gen 0, 85,008 B → Gen 2, 131,072 B → Gen 2. With a 131,072 B payload, fresh allocation measured 51.09 µs and 131,110 B per pass. The reused buffer measured 2.836 µs and 0 B per pass. The fresh allocation rate was 2,448 MiB/s and the Gen 2 rate was 41.57 collections per 1,000 passes. BenchmarkDotNet flagged 1 case with possible multimodality during this run.

## Memory and CPU considerations

MemoryDiagnoser measures process-wide collections and precise managed allocation, including allocations by thread-pool workers. The complete CLI invocation used 107.1 user CPU seconds and 33.41 system CPU seconds over 117.3 elapsed seconds. That scope includes the benchmark orchestration and child processes. [BenchmarkDotNet allocation source](https://github.com/dotnet/BenchmarkDotNet/blob/v0.15.8/src/BenchmarkDotNet/Engines/GcStats.cs)

## Trade-offs

Reusing large buffers reduces allocation and may leave the cost of touching the payload as the main expense. This benchmark uses a single reusable array, with no pool contention, clearing on handoff, or idle retention policy.

## Common mistakes

Use the measured placement probe alongside payload size. Collection counts can vary with GC configuration and allocator pressure.

## When to use

Reuse large arrays when their owner can bound retained capacity and overwrite the relevant payload before it is read again.

## Further reading

[Large object heap](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/large-object-heap)
