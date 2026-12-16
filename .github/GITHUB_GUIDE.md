# GitHub repository guide

The [CI workflow](workflows/ci.yml) defines the Windows and Ubuntu verification matrix. The [workflow guide](workflows/README.md) describes its checks and artifact lifetime. [Copilot instructions](copilot-instructions.md) route to the same engineering rules used for local reviews.

Obtain separate explicit maintainer authorization for the initial staging, commit and push. Confirm the remote, licensing and attribution before that bootstrap. After the first remote run, verify its observed outcome and the required branch rules. Obtain release authorization separately under [PUB-001 and PUB-002](../docs/engineering-guidelines.md#documentation-and-publishing).

## Proposed repository metadata

| Field | Suggested value |
| --- | --- |
| Description | .NET 10 performance lab with reproducible C# benchmarks, a Spectre.Console browser and traceable runtime, CPU and allocation results. |
| Topics | `dotnet`, `dotnet-10`, `csharp`, `benchmarkdotnet`, `performance-engineering`, `memory-optimization`, `garbage-collection`, `concurrency`, `jit`, `native-aot`, `serialization`, `spectre-console` |
