# Architecture

The solution targets `net10.0` with nullable reference types. Build settings and package versions are centralized. The project graph follows [ARCH-001](engineering-guidelines.md#architecture-and-contracts).

```mermaid
flowchart LR
    CLI["Headless CLI"] --> Core
    TUI["Interactive console"] --> Core
    Core --> Workloads
    TUI --> Spectre["Spectre.Console"]
    Micro["Benchmarks.Micro"] --> Core
    Micro --> Workloads
    Micro --> BDN["BenchmarkDotNet"]
    Micro -.->|build order and child process| Probe["RuntimeProbe"]
    Micro -.->|build order and child process| JsonProbe
    Probe --> Workloads
    JsonProbe --> Workloads
    Unit["UnitTests"] --> Core
    Unit --> Workloads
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

The launcher resolves a workspace from an explicit path or from the current directory and its ancestors. It holds a workspace run lease, snapshots measurement inputs and starts the fixed micro host project with an argument list. The launcher validates the evidence and finalizes the bundle before returning the result to the frontend. [Launcher](../src/DotNetPerformanceLab.Core/Execution/BenchmarkLauncher.cs) · [Execution boundary ADR](adr/0001-execution-boundaries.md)

```mermaid
flowchart LR
    Entry["CLI run or interactive menu"] --> Registry["Select catalog ID and profile"]
    Registry --> Launch["Resolve workspace and lease"]
    Launch --> Before["Record source snapshot"]
    Before --> Host["Start Release microbenchmark host"]
    Host --> Route{"Scenario measurement type"}
    Route -->|microbenchmark| BDN["BenchmarkDotNet children"]
    Route -->|standalone measurement| Probe["Runtime or JSON probe"]
    BDN --> Evidence["Raw observations and normalized metrics"]
    Probe --> Evidence
    Evidence --> Check["Check source again and validate evidence"]
    Check --> Bundle["Finalize report bundle"]
```

### Headless CLI flow

`list`, `categories`, `show`, `docs` and `demo` resolve through the catalog. Only `run` launches a measurement host. The CLI writes machine output to stdout and diagnostic text to stderr. [Command dispatcher](../src/DotNetPerformanceLab.Cli/Commands/CliApplication.cs)

```mermaid
flowchart LR
    Args["CLI arguments"] --> Command{"Validated command"}
    Command -->|catalog, documentation, demonstration| Query["Resolve catalog data or guide"]
    Command -->|run| Launch["Await common benchmark launcher"]
    Command -->|invalid| Error["Diagnostic and usage exit code"]
    Query --> Reply["Requested text or JSON on stdout"]
    Launch --> Reply
    Launch -->|failure message| Error
```

### BenchmarkDotNet process isolation

The microbenchmark host resolves exact registered types and builds the job from the profile and scenario. BenchmarkDotNet starts Release children for the measurements. The interactive menu presents the validated results after the launcher completes. [Host](../benchmarks/DotNetPerformanceLab.Benchmarks.Micro/MicroBenchmarkRun.cs) · [BenchmarkDotNet process model](https://benchmarkdotnet.org/articles/guides/how-it-works.html)

```mermaid
sequenceDiagram
    participant F as CLI or console
    participant L as Core launcher
    participant H as Release microbenchmark host
    participant B as BenchmarkDotNet child
    F->>L: Select scenario and profile
    L->>H: Start child host
    H->>B: Build and execute configured benchmark
    B-->>H: Measurements
    H-->>L: Native export and normalized metrics
    L-->>F: Validated result and bundle location
```

The host delegates runtime first use and deployment to the runtime probe in a fresh child process for each sample. It uses a readiness handshake before sampling process memory or releasing a deployed child for warmed execution. The JSON probe measures each first serialization or deserialization in a separate process and exercises generated contracts in trimmed and Native AOT builds. Diagnostic children write their own artifacts. Core matches normalized process results to the raw samples before finalizing a run. [Result provenance ADR](adr/0002-result-provenance.md)

### Result storage and reporting

```mermaid
flowchart LR
    Pending["Pending directory with raw output"] --> Validate["Validate normalized results"]
    Validate -->|completed| Report["Prepare report.md"]
    Validate -->|failure, timeout or cancellation| Diagnostics["Keep available diagnostics"]
    Report --> Manifest["Finalize manifest, report and checksums"]
    Diagnostics --> Manifest
    Manifest -->|promote| Final["Finalized run directory"]
    Final --> CLI["CLI JSON with artifact path"]
    Final --> Console["Console result preview and report paths"]
    Manifest -->|promotion failure| Partial["Return pending directory"]
```

Run bundles are preserved by convention and carry checksums for verification. The launcher retains available raw output for unsuccessful runs. When directory promotion fails, it reports the pending directory. [Result format](RESULT_FORMAT.md)
