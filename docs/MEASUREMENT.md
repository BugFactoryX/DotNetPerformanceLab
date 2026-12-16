# Benchmark methodology

Use the [benchmark engineering rules](engineering-guidelines.md#benchmark-engineering) as the requirements and this guide when planning the experiment.

1. State the decision, the baseline and comparable variants. Define the operation and equivalent outputs. Test representative data and edge cases before measuring.
2. Record input parameters, seed and data identity. Fix the setup, cleanup and timed boundary. Add a separate setup measurement when setup changes the performance trade-off.
3. Use a Release build in a controlled environment and the intended out-of-process BenchmarkDotNet runtime. Compare steady-state measurements under the same runtime and workload conditions. Record actual warmup, sample count and iteration policy. [BenchmarkDotNet jobs](https://benchmarkdotnet.org/articles/configs/jobs.html)
4. Report time with units, baseline ratios, dispersion and sample count. Include allocations and collection statistics where relevant. Report process CPU separately from elapsed time. For a future load test, record throughput, request latency percentiles and error or drop rates.
5. Link observed results to the run bundle and its source identity. Include runtime and SDK, host and OS, workload and toolchain. Explain uncertainty and environmental limits. [BenchmarkDotNet good practices](https://benchmarkdotnet.org/Guides/GoodPractices.htm)

| Profile | Purpose |
| --- | --- |
| Microbenchmark smoke | BenchmarkDotNet Dry with a reduced parameter grid. It checks generated Release executables, registry selection and measured output. |
| Microbenchmark standard | Full parameter grid in a Release process. One launch per case, six to nine warmup iterations and twelve to eighteen measurement iterations, with a 250 ms target per iteration. BenchmarkDotNet pilots the invocation batch and selects when to stop within those bounds. |
| Cached file I/O standard | Full file-size and buffer grid in Release using the BenchmarkDotNet Monitoring strategy. One operation per iteration, six warmups and fifteen measurements bound disk traffic. Files are created in a private temp directory. The profile measures cached filesystem behavior. |
| Process smoke | Reduced first-use sampling or framework-dependent publication and readiness verification. |
| Process standard | Independent first-use child processes, or fresh process launches of the supported deployment modes. Uses the operation boundaries documented in each lesson. |
| Runtime diagnostics | Separate process launches for JIT code inspection or timed fixed-work CPU counters. Outputs accompany the standard bundle in designated raw subdirectories. |

JSON first-use elapsed time is measured inside fresh children around the serializer call. Streaming peak working set and trim or Native AOT compatibility are separate observations in the associated raw evidence. The working set includes input and runtime memory alongside the operation. [First JSON use](benchmarks/serialization/json-first-use/README.md) · [Streaming JSON](benchmarks/serialization/streaming/README.md)

The ETAP 2 calibration pass on Ubuntu 24.04 under WSL2 covered all 65 cases at a 125 ms target with six warmups and fifteen actual iterations. Across the native exports, 205 of 975 actual workload iterations fell below 100 ms, and the raw durations ranged from 37.9 to 597.0 ms. That observation motivated the 250 ms target. Adaptive stopping lets the engine spend additional iterations on noisier cases within the standard budget. The final pass recorded 1,157 actual workload iterations of at least 100 ms, with nine cases flagged for possible multimodality.

Review actual sample counts and dispersion alongside the engine's measurement warnings. Independent repeated sessions on a controlled host are needed for regression thresholds. See the [benchmark catalog](BENCHMARK_INDEX.md) for observed ETAP 2 results.
