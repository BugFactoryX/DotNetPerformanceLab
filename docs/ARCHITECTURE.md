# Architecture

The solution targets `net10.0` with nullable reference types. Build settings and package versions are centralized. The project graph follows [ARCH-001](engineering-guidelines.md#architecture-and-contracts).

```mermaid
flowchart LR
    CLI["Cli"] --> Core
    TUI["Console"] --> Core
    Core --> Workloads
    TUI --> Spectre["Spectre.Console"]
    Micro["Benchmarks.Micro"] --> Core
    Micro --> Workloads
    Micro --> BDN["BenchmarkDotNet"]
    Micro -->|child process| Probe["RuntimeProbe"]
    Micro -->|child process| JsonProbe
    Probe --> Workloads
    JsonProbe --> Workloads
    Unit["UnitTests"] --> Core
    Shell["CliTests"] --> CLI
    Shell --> TUI
    Shell --> Micro
```

| Project | Owns |
| --- | --- |
| [Core](../src/DotNetPerformanceLab.Core/DotNetPerformanceLab.Core.csproj) | Explicit catalog, stable IDs, process launch, source identity and run artifacts. |
| [Workloads](../src/DotNetPerformanceLab.Workloads/DotNetPerformanceLab.Workloads.csproj) | Deterministic fixtures and package-free operations shared by demonstration, measurement and equivalence tests. |
| [CLI](../src/DotNetPerformanceLab.Cli/DotNetPerformanceLab.Cli.csproj) | Headless argument dispatch and plain text or JSON on stdout. |
| [Console](../src/DotNetPerformanceLab.Console/DotNetPerformanceLab.Console.csproj) | Terminal capability routing, typed Spectre.Console menu and plain headless output. |
| [Microbenchmark host](../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/DotNetPerformanceLab.Benchmarks.Micro.csproj) | Standalone executable with BenchmarkDotNet, exact registered types and measurement export. The Newtonsoft.Json and protobuf-net benchmark adapters are hosted here. |
| [Runtime probe](../benchmarks/DotNetPerformanceLab.RuntimeProbe/DotNetPerformanceLab.RuntimeProbe.csproj) | Minimal publishable executable for first-use JIT, JIT diagnostics, SIMD CPU measurements and startup readiness. |
| [JSON probe](../benchmarks/DotNetPerformanceLab.JsonProbe/DotNetPerformanceLab.JsonProbe.csproj) | Package-free executable for isolated serializer first use, working-set observations and publish compatibility. |
| [UnitTests](../tests/DotNetPerformanceLab.UnitTests/DotNetPerformanceLab.UnitTests.csproj) | Catalog validation, equivalent workload semantics, parser edge cases and artifact validation. |
| [CliTests](../tests/DotNetPerformanceLab.CliTests/DotNetPerformanceLab.CliTests.csproj) | Child-process contracts, output capture on cancellation and scripted terminal behavior. |

## Startup and catalog

Both frontends use [BenchmarkCatalog.Default](../src/DotNetPerformanceLab.Core/Catalog/BenchmarkCatalog.cs). It declares the ten categories and the implemented descriptors. Each benchmark ID has the form `category.scenario`. Duplicate IDs and categories, invalid slugs and unknown categories are rejected at construction.

The [console entry point](../src/DotNetPerformanceLab.Console/Program.cs) checks redirection before creating an interactive Spectre.Console instance. Terminal capabilities are detected without CI profile enrichment. The [application](../src/DotNetPerformanceLab.Console/Presentation/ConsoleApplication.cs) requires both interactivity and ANSI support before showing a menu. Help, list and error output use plain text writers. The CLI is a separate executable.

## Measurement boundary

The [launcher](../src/DotNetPerformanceLab.Core/Execution/BenchmarkLauncher.cs) resolves a workspace and runs the fixed micro host project with an argument list. The [micro host](../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/MicroBenchmarkRun.cs) resolves exact types from the catalog in its own assembly. BenchmarkDotNet creates the Release measurement process. The presentation layer awaits completion. The launcher validates evidence and finalizes an immutable bundle after the timed operation. [Execution boundary ADR](adr/0001-execution-boundaries.md) · [BenchmarkDotNet process model](https://benchmarkdotnet.org/articles/guides/how-it-works.html)

The host delegates runtime first use and deployment to the runtime probe in a fresh child process for each sample. It uses a readiness handshake before sampling process memory or releasing a deployed child for warmed execution. The JSON probe measures each first serialization or deserialization in a separate process and exercises generated contracts in trimmed and Native AOT builds. Diagnostic children write their own artifacts. Core matches normalized process results to the raw samples before finalizing a run. [Result provenance ADR](adr/0002-result-provenance.md)
