# Task and ValueTask completion

## Problem statement

Does the completion representation affect a frequently successful call that may complete inline or suspend?

## Technical background

A completed Task is a reference object. A ValueTask can carry a result or wrap another completion source, depending on how the operation completes.

## Implementations

Both variants execute the same deterministic transform and deliver one result. In the first group the result is available immediately. In the second group both implementations yield to the scheduler before computing. Each `ValueTask<int>` is consumed once per call. [Workload](../../../../src/DotNetPerformanceLab.Workloads/Concurrency/CompletionWorkload.cs) · [Synchronous completion benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Concurrency/CompletedTaskBenchmarks.cs) · [Asynchronous completion benchmark](../../../../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/Concurrency/SuspendedTaskBenchmarks.cs)

## Benchmark methodology

`TaskCompletion` is the baseline within each completion path. The `Size` parameter selects input value 16 or 256 for the same 16-round transform. Each operation delivers one result. Compare variants within a group. The suspended group includes scheduler handoff and completion of the async state machine. The standard Release jobs run out of process. MemoryDiagnoser reports managed bytes and collection counts. Runtime settings appear in the child process log. [Equivalence and lifecycle tests](../../../../tests/DotNetPerformanceLab.UnitTests/Workloads/CompletionWorkloadTests.cs)

## Execution instructions

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo concurrency.task-valuetask
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run concurrency.task-valuetask --profile standard
```

Run from the workspace root after [restoring and building in Release](../../../GETTING_STARTED.md). The CLI reports the artifact directory. [Measurement guide](../../../MEASUREMENT.md) · [Benchmark catalog](../../../BENCHMARK_INDEX.md)

## Actual measured results

BenchmarkDotNet standard run `20261215T155104102Z-0374e8bcc0004875a7093cb855ba6a48` ran on 2026-12-15 15:51:04–15:53:04 UTC. The environment was Ubuntu 24.04.5 LTS in Docker on WSL2, an 11th Gen Intel(R) Core(TM) i7-11800H @ 2.30GHz, 15.49 GiB visible RAM, SDK 10.0.405, runtime .NET 10.0.16, Release `net10.0` and BenchmarkDotNet 0.15.8.

Source SHA-256 `b062256aec4f9abd3421f5f231d5fdcc08781bc9d80e56cc39aa837971999624`. Each case used 6–9 warmups and 18 actual iterations, retaining 15–18 samples. See `artifacts/runs/20261215T155104102Z-0374e8bcc0004875a7093cb855ba6a48/` for the manifest, complete JSON, Markdown report, native observations and checksums.

The generated processes logged **Workstation GC** with 16 logical processors, worker min/max 16/32767, I/O min/max 1/1000 and Interactive latency mode. Worker bounds are the configured thread-pool limits. The workload's concurrency is described above.

Time and allocation are per reported operation. Error is the BenchmarkDotNet confidence interval half-width. Ratio divides Mean by the baseline Mean for the same parameters. GC columns count collections per 1,000 operations. Throughput divides completed units by Mean in seconds.

### Synchronous completion

The reported operation is **operation completed**. Throughput is in **completions per second**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | Throughput/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | TaskCompletion (baseline) | 34 | 33.77 | 4.605 | 4.927 | 1 | 72 | 0.00558 | 0 | 0 | 29,410,000 | 18 |
| Size=16 | ValueTaskCompletion | 13.05 | 12.99 | 1.36 | 1.396 | 0.3838 | 0 | 0 | 0 | 0 | 76,630,000 | 17 |
| Size=256 | TaskCompletion (baseline) | 29.02 | 27.45 | 5.881 | 6.293 | 1 | 72 | 0.005649 | 0 | 0 | 34,460,000 | 18 |
| Size=256 | ValueTaskCompletion | 10.47 | 10.23 | 0.9346 | 1 | 0.3607 | 0 | 0 | 0 | 0 | 95,530,000 | 18 |

### Asynchronous completion

The reported operation is **operation completed**. Throughput is in **completions per second**.

| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | B/op | Gen 0 | Gen 1 | Gen 2 | Throughput/s | N |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Size=16 | TaskCompletion (baseline) | 3,039 | 3,097 | 301.9 | 296.5 | 1 | 99 | 0 | 0 | 0 | 329,000 | 16 |
| Size=16 | ValueTaskCompletion | 3,074 | 2,958 | 668.3 | 686.3 | 1.011 | 104 | 0 | 0 | 0 | 325,400 | 17 |
| Size=256 | TaskCompletion (baseline) | 5,600 | 5,605 | 1,331 | 1,424 | 1 | 101 | 0 | 0 | 0 | 178,600 | 18 |
| Size=256 | ValueTaskCompletion | 2,336 | 2,350 | 250.9 | 234.7 | 0.4171 | 104 | 0 | 0 | 0 | 428,100 | 15 |

## Result interpretation

At input 256, completed Task and ValueTask measured 29.02 ns and 10.47 ns and allocated 72 and 0 B per call, respectively. With a scheduler handoff, the corresponding means were 5.6 µs and 2.336 µs with 101 and 104 B per call. The scheduler handoff belongs to the suspended group. BenchmarkDotNet flagged 1 case with short iterations and 2 cases with possible multimodality during this run.

## Memory and CPU considerations

MemoryDiagnoser measures process-wide collections and precise managed allocation, including allocations by thread-pool workers. The complete CLI invocation used 190.6 user CPU seconds and 50.38 system CPU seconds over 120.6 elapsed seconds. That scope includes the benchmark orchestration and child processes. [BenchmarkDotNet allocation source](https://github.com/dotnet/BenchmarkDotNet/blob/v0.15.8/src/BenchmarkDotNet/Engines/GcStats.cs)

## Trade-offs

`ValueTask<T>` can store an immediately available value inline. It brings a stricter consumption contract and can still use a heap-backed representation when an operation suspends. The scheduler sample varies by runtime and load.

## Common mistakes

Consume each ValueTask once. Report completions per operation, with `Size` as an input value.

## When to use

Consider ValueTask when inline completion is common and the callers can meet its consumption contract.

## Further reading

[ValueTask<T> consumption contract](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask-1)
