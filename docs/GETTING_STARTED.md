# Getting started

Install Git and the exact .NET SDK in [global.json](../global.json). Use PowerShell 7.4 or later to run the full [verification script](../eng/verify.ps1).

```sh
dotnet --version
dotnet restore DotNetPerformanceLab.slnx --locked-mode
dotnet build DotNetPerformanceLab.slnx -c Release --no-restore
```

## Headless CLI

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- --help
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- list --format json
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- categories --format json
```

`list` prints registered benchmark descriptors. `categories` prints the category IDs, names and registered counts. Both support `--format text` or `--format json`.

```sh
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- show collections.membership
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- docs collections.membership
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- demo collections.membership
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run collections.membership --profile smoke
dotnet run --project src/DotNetPerformanceLab.Cli -c Release --no-build -- run collections.membership --profile standard
```

`run` defaults to the standard profile and discovers the workspace from the current directory. Use `--workspace <path>` from a different directory. The workspace needs the pinned SDK, Git, and locked restore assets. The returned JSON identifies the artifact directory and the run status. Microbenchmarks execute in BenchmarkDotNet Release children. Runtime and JSON first-use scenarios each launch the relevant standalone probe for each observation. Deployment and JSON first-use standard profiles verify applicable publish modes, which may require runtime packs and a native linker. [Deployment guide](benchmarks/runtime/deployment/README.md) · [First JSON use](benchmarks/serialization/json-first-use/README.md)

## Interactive console

```sh
dotnet run --project src/DotNetPerformanceLab.Console -c Release --no-build
dotnet run --project src/DotNetPerformanceLab.Console -c Release --no-build -- --list
```

Use an interactive ANSI terminal to select a category with the arrow keys and Enter, then select the benchmark ID. The action menu opens the packaged guide, runs the demonstration, or starts an out-of-process run. The result view shows up to ten measured cases and identifies the full Markdown report and numeric evidence. Launch from the workspace for measurements. Use `--list` or `--help` for plain output in redirected environments.

## Benchmark host metadata

```sh
dotnet run --project benchmarks/DotNetPerformanceLab.Benchmarks.Micro -c Release --no-build -- --info
```

`--info` gives the loaded engine version, target framework and number of registrations. It is a startup check.

## Automation and publish

Exit code `0` indicates success, `1` indicates execution failure, and `2` indicates invalid arguments or an unavailable interactive terminal for the menu. Exit code `3` indicates a missing workspace, document or executable. A host that starts and fails during SDK selection, build or measurement returns `1` and records its logs in the run bundle. Exit codes `124` and `130` indicate a deadline and cancellation. Machine data goes to stdout and diagnostics go to stderr. The CLI writes redirected streams in UTF-8.

```powershell
pwsh -NoProfile -File ./eng/verify.ps1
dotnet artifacts/publish/cli/DotNetPerformanceLab.Cli.dll --help
dotnet artifacts/publish/console/DotNetPerformanceLab.Console.dll --list
```

An absolute DLL path also works from another working directory when the .NET 10 runtime is installed. See the [development guide](DEVELOPMENT_GUIDE.md) for the verification outputs.
