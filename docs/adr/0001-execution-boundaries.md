# 0001 – Execution boundaries

**Status** Accepted

## Context

The lab needs a scriptable process, an interactive terminal and a measurement engine. The UI can allocate memory, consume CPU and depend on ANSI or interactive input.

## Decision

Use a package-free shared Core, an independent CLI, a Spectre.Console executable and a separate BenchmarkDotNet executable. Core owns the explicit catalog. The caller treats measurement as a process boundary. Adopt the frontend and engine projects during foundation so their startup and dependency isolation can be tested before introducing the workload.

## Consequences

Both frontends share one catalog. Headless output stays stable across terminal configurations. A real benchmark needs a validated process plan and workspace, which are scheduled with the first workload. Extra reusable workload code gains a project when its consumers exist.
