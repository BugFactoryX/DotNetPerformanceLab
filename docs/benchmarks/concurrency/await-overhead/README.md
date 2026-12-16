# Async and await wrapper overhead

## Problem statement

How much work does an additional async/await wrapper add around an otherwise identical call?

## Technical background

An async state machine coordinates completion and continuation. A synchronous completion can take the fast path through that machinery.

## Implementations

The completed group returns a completed task, awaits that same task in a wrapper, or runs the same transform synchronously. The pipeline group returns an existing pipeline task or awaits it in an additional wrapper. Each pipeline stage yields and applies the same deterministic transform. [Workload](../../../../src/DotNetPerformanceLab.Workloads/Concurrency/CompletionWorkload.cs) · [Completed wrapper benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Concurrency/CompletedWrapperBenchmarks.cs) · [Pipeline wrapper benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Concurrency/PipelineWrapperBenchmarks.cs)

## Benchmark methodology

`ReturnTask` is the baseline in both groups. The completed group uses input 16 or 256. The pipeline uses input 53 and one or four sequential stages. One operation completes one result or one pipeline. There are no timers. The additional yield and continuation scheduling in the pipeline is shared by the compared variants. The standard Release jobs run out of process. MemoryDiagnoser reports managed bytes and collection counts. Runtime settings appear in the child process log. [Equivalence and lifecycle tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/CompletionWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo concurrency.await-overhead
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run concurrency.await-overhead --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md). The CLI reports the artifact directory. [Measurement guide](../../../MEASUREMENT.md) · [Benchmark catalog](../../../BENCHMARK_INDEX.md)

## Actual measured results

BenchmarkDotNet standard run `20261215T155304984Z-7e0126fd73e04aefbdb43e20aadc3512` ran on 2026-12-15 15:53:04–15:55:35 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, an 11th Gen Intel(R) Core(TM) i7-11800H @ 2.30GHz, 15.49 GiB visible RAM, SDK 10.0.405, runtime .NET 10.0.16, Release `net10.0` and BenchmarkDotNet 0.15.8.

Source SHA-256 `b062256aec4f9abd3421f5f231d5fdcc08781bc9d80e56cc39aa837971999624`. Each case used 6–9 warmups and 18 actual iterations, retaining 15–18 samples. See `artifacts/runs/20261215T155304984Z-7e0126fd73e04aefbdb43e20aadc3512/` for the manifest, complete JSON, Markdown report, native observations and checksums.

The generated processes logged **Workstation GC** with 16 logical processors, worker min/max 16/32767, I/O min/max 1/1000 and Interactive latency mode. Worker bounds are the configured thread-pool limits. The workload's concurrency is described above.

Time and allocation are per reported operation. Error is the BenchmarkDotNet confidence interval half-width. Ratio divides Mean by the baseline Mean for the same parameters. GC columns count collections per 1,000 operations. Throughput divides completed units by Mean in seconds.

### Completed wrapper

The reported operation is **operation completed**. Throughput is in **completions per second**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | Throughput/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | ReturnTask (baseline) | 21.24 | 20.7 | 3.212 | 3.155 | 1 | 72 | 0.005731 | 0 | 0 | 47,080,000 | 16 |
| Size=16 | AwaitTask | 67.55 | 57.64 | 25.37 | 26.06 | 3.181 | 144 | 0.01134 | 0 | 0 | 14,800,000 | 17 |
| Size=16 | Synchronous | 13.29 | 13.34 | 1.148 | 1.128 | 0.6258 | 0 | 0 | 0 | 0 | 75,240,000 | 16 |
| Size=256 | ReturnTask (baseline) | 21.43 | 21.18 | 2.503 | 2.57 | 1 | 72 | 0.005712 | 0 | 0 | 46,660,000 | 17 |
| Size=256 | AwaitTask | 29.61 | 29.62 | 1.687 | 1.578 | 1.382 | 144 | 0.01148 | 0 | 0 | 33,770,000 | 15 |
| Size=256 | Synchronous | 10.9 | 10.98 | 0.9586 | 1.026 | 0.5088 | 0 | 0 | 0 | 0 | 91,700,000 | 18 |

### Pipeline wrapper

The reported operation is **pipeline completed**. Throughput is in **pipelines per second**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | Throughput/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Steps=1 | ReturnTask (baseline) | 2,534 | 2,538 | 346 | 370.3 | 1 | 207 | 0.009092 | 0 | 0 | 394,700 | 18 |
| Steps=1 | AwaitTask | 2,464 | 2,458 | 419.9 | 431.2 | 0.9724 | 322 | 0.02311 | 0 | 0 | 405,900 | 17 |
| Steps=4 | ReturnTask (baseline) | 27,430 | 27,300 | 1,554 | 1,662 | 1 | 526 | 0 | 0 | 0 | 36,460 | 18 |
| Steps=4 | AwaitTask | 20,280 | 20,060 | 3,753 | 3,854 | 0.7393 | 638 | 0 | 0 | 0 | 49,310 | 17 |

## Result interpretation

For the completed input 256, the direct Task path took 21.43 ns with 72 B per call. The await wrapper took 29.61 ns with 144 B, and the synchronous path took 10.9 ns with 0 B. With four pipeline stages, returning and awaiting took 27.43 µs and 20.28 µs with 526 and 638 B per pipeline, respectively. BenchmarkDotNet flagged 3 cases with possible multimodality during this run.

## Memory and CPU considerations

MemoryDiagnoser measures process-wide collections and precise managed allocation, including allocations by thread-pool workers. The complete CLI invocation used 238.1 user CPU seconds and 63.86 system CPU seconds over 151 elapsed seconds. That scope includes the benchmark orchestration and child processes. [BenchmarkDotNet allocation source](https://github.com/dotnet/BenchmarkDotNet/blob/v0.15.8/src/BenchmarkDotNet/Engines/GcStats.cs)

## Trade-offs

Returning an existing task can avoid an additional state machine. An await wrapper is useful when it manages resources, errors or follow-up work after completion. The synchronous path applies when the result is available inline.

## Common mistakes

Compare within the completed and pipeline groups separately. The synchronous return has equivalent result semantics only in the completed example.

## When to use

Return the underlying task directly when the wrapper only forwards completion. Await it when the wrapper must act after completion.

## Further reading

[Asynchronous programming scenarios](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/async-scenarios)
