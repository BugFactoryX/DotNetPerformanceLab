# DotNetPerformanceLab

![DotNetPerformanceLab, a .NET performance engineering lab for CPU, memory and runtime behavior](docs/assets/dotnet-performance-lab.svg)

[![.NET 10 SDK](https://img.shields.io/badge/.NET-10-6755c7?style=flat-square&logo=dotnet&logoColor=white)](global.json)
[![BenchmarkDotNet 0.15.8](https://img.shields.io/badge/BenchmarkDotNet-0.15.8-287b72?style=flat-square)](benchmarks/README.md)
[![32 registered scenarios](https://img.shields.io/badge/scenarios-32-376286?style=flat-square)](docs/BENCHMARK_INDEX.md)

[Getting started](#getting-started) · [Benchmark catalog](docs/BENCHMARK_INDEX.md) · [Measured results](#performance-results) · [Architecture](docs/ARCHITECTURE.md)

## Project overview

DotNetPerformanceLab is an educational .NET performance engineering lab. Each C# benchmarking study pairs a deterministic workload with a baseline, tested variants and a guide that explains the measured trade-offs. Use it to investigate CPU and memory optimization, garbage collection, async and concurrency, JIT compilation, SIMD, Native AOT and serialization performance.

The Spectre.Console application browses the registry, opens guides and runs measurements. The headless CLI exposes the same scenarios to scripts. Release child processes collect timings, managed allocations and runtime evidence with the benchmark workload and measurement profile recorded in the run bundle.

## Getting started

Install Git and the exact .NET SDK declared in [global.json](global.json). Use your existing checkout or, once the source is available on GitHub, clone the configured repository.

```sh
git clone https://github.com/BugFactoryX/DotNetPerformanceLab.git
cd DotNetPerformanceLab
```

Run these commands from the repository root.

```sh
dotnet restore DotNetPerformanceLab.slnx --locked-mode --configfile NuGet.Config
dotnet build DotNetPerformanceLab.slnx -c Release --no-restore
dotnet run --project src/DotNetPerformanceLab.Console -c Release --no-build
```

The interactive menu needs an ANSI terminal. Use the CLI in automation. A smoke run verifies the measured execution path. Switch the profile to `standard` for the configured measurements.

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- list --format json
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- docs memory.segment-parse
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run memory.segment-parse --profile smoke
dotnet test DotNetPerformanceLab.slnx -c Release --no-build
```

See the [command and exit-code reference](docs/GETTING_STARTED.md) for workspace selection, publish and redirected output.

## Application showcase

Choose a benchmark category or use the headless CLI when scriptable output is needed. The images capture a running Release build.

![Spectre.Console main menu and benchmark category counts](docs/assets/console-categories.png)

The console shows a preview of measured cases and prints the paths to the complete report and numeric evidence. This view comes from an actual standard run of the delimited integer parsing scenario. [Capture evidence](docs/benchmarks/memory/segment-parse/README.md#console-capture)

![Console results for a standard integer parsing run, with mean time, allocation and report paths](docs/assets/console-results.png)

<details>
<summary>Explore scenario selection, documentation and execution</summary>

![Memory and allocation benchmarks, including delimited integer parsing](docs/assets/console-scenarios.png)

![Actions for the integer parsing benchmark](docs/assets/console-actions.png)

![Packaged delimited integer parsing guide displayed in the console](docs/assets/console-guide.png)

![The console has started a standard measurement and offers cancellation](docs/assets/console-measurement.png)

</details>

## Technology stack

| Technology | Use in the lab |
| --- | --- |
| .NET 10 and C# | Release workloads, deterministic fixtures and a shared registry |
| BenchmarkDotNet | Isolated microbenchmark jobs, allocation diagnostics and native exports |
| Spectre.Console | Interactive categories, scenario actions and run results |
| xUnit and GitHub Actions | Workload, process and terminal tests with a Windows and Linux verification workflow |
| Native AOT, ReadyToRun and SIMD | Deployment, startup, JIT and vectorization experiments |
| System.Text.Json, Newtonsoft.Json and protobuf-net | Serializer comparisons, source generation, streaming and binary payloads |

## Benchmark catalog

| Category | Studies | Topics |
| --- | ---: | --- |
| [Collections & Algorithms](docs/BENCHMARK_INDEX.md#collections--algorithms) | 4 | Membership, iteration, dictionary lookup and capacity |
| [Memory & Allocation](docs/BENCHMARK_INDEX.md#memory--allocation) | 4 | Span parsing, pooling, stack buffers and boxing |
| [Strings & Text Processing](docs/BENCHMARK_INDEX.md#strings--text-processing) | 1 | String construction |
| [Garbage Collection](docs/BENCHMARK_INDEX.md#garbage-collection) | 3 | Object lifetimes, large objects and collector modes |
| [Async & Concurrency](docs/BENCHMARK_INDEX.md#async--concurrency) | 6 | Task completion, awaits, scheduling, contention and channels |
| [Runtime & Compilation](docs/BENCHMARK_INDEX.md#runtime--compilation) | 7 | Invocation, tiering, Dynamic PGO, SIMD, dispatch and deployment |
| [Serialization & Data Processing](docs/BENCHMARK_INDEX.md#serialization--data-processing) | 7 | JSON, Protobuf, UTF-8, streaming and file I/O |

The [full catalog](docs/BENCHMARK_INDEX.md) lists each scenario's ID, workload, implementation status and guide. Database, HTTP and diagnostics category entries appear as roadmap categories in the registry.

## Performance results

These are archived Release observations on Ubuntu 24.04.5 LTS in Docker on WSL2, an Intel Core i7-11800H and .NET 10.0.16 with BenchmarkDotNet 0.15.8.

| Workload | Baseline | Variant | Observation |
| --- | --- | --- | --- |
| Parse one record of 4,096 integers | Split | ReadOnlySpan | 89.11 → 51.61 µs and 196,632 → 0 B allocated per record. [Parsing study](docs/benchmarks/memory/segment-parse/README.md#actual-measured-results) |
| Write a 512-row snapshot to an owned payload | System.Text.Json | Protocol Buffers | 152.0 → 56.35 µs and 22,770 → 11,138 B of encoded output. [Serialization study](docs/benchmarks/serialization/json-binary/README.md#actual-measured-results) |

Fixed input sizes, serializer configuration and the recorded hardware shape these observations. The guides report dispersion, sample counts, workload boundaries and source identity. Compare fresh runs on representative data and hardware before using these figures in a performance decision.

## Architecture

```mermaid
flowchart LR
    CLI["Headless CLI"] --> Core["Core registry and launcher"]
    Console["Spectre.Console"] --> Core
    Core --> Workloads["Deterministic workloads"]
    Core -->|process boundary| Host["Release benchmark host"]
    Host --> Workloads
    Host --> Engine["BenchmarkDotNet children or runtime probes"]
    Engine --> Evidence["Run bundle and report"]
```

The [architecture guide](docs/ARCHITECTURE.md) traces dependency ownership, CLI dispatch, process isolation, measurement execution and result storage.

## Project structure

| Path | Responsibility |
| --- | --- |
| [src/](src/) | CLI, interactive console, Core and deterministic workloads |
| [benchmarks/](benchmarks/) | BenchmarkDotNet host and isolated runtime and JSON probes |
| [tests/](tests/) | Workload equivalence, process contracts and interactive menu coverage |
| [docs/](docs/) | Benchmark lessons, methodology, architecture and governance |
| [eng/](eng/) · [.github/workflows/](.github/workflows/) | Local verification and Windows/Linux CI configuration |

## Benchmark methodology and testing

Compare variants with equivalent observable behavior using a deterministic input and declared baseline. Use Release and the standard profile for performance observations. The launcher retains raw output, normalized metrics, source identity and checksums. [Measurement methodology](docs/MEASUREMENT.md) · [Result format](docs/RESULT_FORMAT.md)

Run `pwsh -NoProfile -File ./eng/verify.ps1` for locked restore, Release build and tests, formatting, docs checks and published-app smoke. The workflow invokes the same gate on Windows and Linux. [Contributing guide](CONTRIBUTING.md#verification) · [CI workflow](.github/workflows/ci.yml)

## Documentation and engineering governance

Start with the [documentation index](docs/README.md) or the [agent instructions](AGENTS.md). The [governance guides](docs/engineering-guidelines.md#development-governance) cover rule ownership, risk-based review and verifiable checks.

## Roadmap and contributing

The [roadmap](docs/ROADMAP.md) records delivered stages and candidates for future work. The [contributing guide](CONTRIBUTING.md) explains how to verify an experiment and prepare it for review.

## License

The project's distribution terms are pending a maintainer decision. The [third-party notices](THIRD_PARTY_NOTICES.md) include the MIT notice for the material from DesignPatterns.
