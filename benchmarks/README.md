# Benchmark hosts

[DotNetPerformanceLab.Benchmarks.Micro](DotNetPerformanceLab.Benchmarks.Micro/DotNetPerformanceLab.Benchmarks.Micro.csproj) owns BenchmarkDotNet. Build in Release and use `--info` to verify startup, the .NET target and the current registry count.

The [benchmark catalog](../docs/BENCHMARK_INDEX.md) lists the available scenarios. Start measurements through the CLI or console so that the launcher records source identity, environment and run artifacts. Use the [measurement guide](../docs/MEASUREMENT.md) and [benchmark template](../docs/BENCHMARK_TEMPLATE.md) when adding a workload.
