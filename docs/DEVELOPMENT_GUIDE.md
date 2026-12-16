# Development guide

## Change an existing component

1. Read the [agent instructions](../AGENTS.md) for each affected path and identify its owning project.
2. Verify the pinned SDK and restore in locked mode. Add a registry entry when its workload and equivalence evidence exist.
3. Keep commands, tests and docs aligned. Use the [contribution checks](../CONTRIBUTING.md#verification) and record platform-specific evidence.

## Terminal compatibility

The console disables default Spectre.Console CI enrichment and checks terminal capabilities before prompting. In Spectre.Console 0.57.2 the default GitHub enricher matches `GITHUB_ACTIONS=true`, enables ANSI and disables interactivity. [Spectre.Console source](https://github.com/spectreconsole/spectre.console/blob/0.57.2/src/Spectre.Console/Enrichment/CI/GitHubEnricher.cs)

A read-only Ubuntu reproduction of DesignPatterns at `453f3fe3e9592ef85992271b3ae3cade6e3dd200` passed 250 tests with the CI flag unset. The same suite had 65 failures with the flag enabled, when fixtures relied on the initial profile capabilities. [Reference CI job](https://github.com/BugFactoryX/DesignPatterns/actions/runs/49229912722/job/151451161785)

The lab's [console tests](../tests/DotNetPerformanceLab.CliTests/ConsoleMenuTests.cs) exercise the production Spectre settings with an injected GitHub Actions environment. They also use the Spectre test console with explicit capabilities, width and key input. The [child process tests](../tests/DotNetPerformanceLab.CliTests/ApplicationProcess.cs) run the compiled executables from temporary working directories with redirected streams and the GitHub Actions environment flag. Verify machine output as JSON and plain terminal contracts through stdout, stderr and exit codes.

## Diagnose the gate

Read the first failed restore, compile, test, format, publish or smoke check. TRX files identify failing test cases. The publish directories contain the framework-dependent app assemblies. The smoke report records startup checks and completed BenchmarkDotNet Dry or standalone cases for each registered scenario. The smoke bundles retain native build and runner logs. Standard timings and regression decisions follow the [measurement guide](MEASUREMENT.md).
