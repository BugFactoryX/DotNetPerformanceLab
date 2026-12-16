# 0001 – Execution boundaries

**Status** Accepted

## Context

The lab needs a scriptable process, an interactive terminal and a measurement engine. The UI can allocate memory, consume CPU and depend on ANSI or interactive input.

## Decision

Use a package-free shared Core, an independent CLI, a Spectre.Console executable and a separate BenchmarkDotNet executable. Core owns the explicit catalog. The caller treats measurement as a process boundary. Adopt the frontend and engine projects during foundation so their startup and dependency isolation can be tested before introducing the workload.

## Consequences

Both frontends share one catalog. Headless output stays stable across terminal configurations. Core resolves a workspace and launches the registered host. The host chooses BenchmarkDotNet or a process probe, and the same result bundle reaches either frontend. Workloads provides deterministic fixtures and benchmark logic across the measured processes and demonstrations. [Current execution flows](../ARCHITECTURE.md#measurement-boundary)
