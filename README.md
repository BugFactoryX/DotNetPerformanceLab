# DotNetPerformanceLab

DotNetPerformanceLab is an educational .NET 10 performance engineering lab. It includes a headless CLI, a Spectre.Console browser and 32 scenarios with tested variants, BenchmarkDotNet studies and separate process and deployment measurements.

## Quick start

Install the SDK pinned in [global.json](global.json). Run these commands from the repository root.

```sh
dotnet restore DotNetPerformanceLab.slnx --locked-mode
dotnet build DotNetPerformanceLab.slnx -c Release --no-restore
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- list --format json
dotnet run --project src/DotNetPerformanceLab.Console -c Release --no-build
```

In a redirected terminal, pass `--list` or `--help` to the console app. The CLI works with redirected input and output and reports benchmark IDs separately from category counts.

## Available features

- Browse ten categories and run any of the 32 registered scenarios through the CLI and the interactive menu.
- List benchmark metadata or category counts as plain text or JSON from the independent CLI.
- Explore collections, text, memory, garbage collection, async and concurrency, JIT compilation, Dynamic PGO, SIMD, method dispatch and deployment modes. [Benchmark catalog](docs/BENCHMARK_INDEX.md)
- Compare JSON serializers and metadata modes, buffered and incremental processing, UTF-8 paths, cached file I/O and Protocol Buffers. [Benchmark catalog](docs/BENCHMARK_INDEX.md)
- Open a guide, run a small demonstration or start a separate measurement using a registered ID.
- Run the Release verification script to check build, tests, published commands and real BenchmarkDotNet and child-process smoke runs.

## Roadmap

The [ETAP roadmap](docs/ROADMAP.md) covers the planned cross-run comparison and expanded result views.

## Documentation

- [Getting started](docs/GETTING_STARTED.md) for executable commands and exit codes.
- [Architecture](docs/ARCHITECTURE.md) for project boundaries and the measurement process.
- [Development guide](docs/DEVELOPMENT_GUIDE.md) and [contribution guide](CONTRIBUTING.md) for the verification workflow.
- [Measurement methodology](docs/MEASUREMENT.md) and [result format](docs/RESULT_FORMAT.md) for benchmark evidence.
- [Engineering governance](docs/engineering-guidelines.md) and [ADRs](docs/adr/README.md) for rules and architectural decisions.
- [Upstream notices](THIRD_PARTY_NOTICES.md) for the DesignPatterns material used here.
