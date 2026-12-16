# DotNetPerformanceLab engineering guidelines

[AGENTS.md](../AGENTS.md) provides the repository invariants and task routing. This document owns technical rules and engineering defaults. Use the [architecture](ARCHITECTURE.md) for dependency boundaries and the [contribution guide](../CONTRIBUTING.md) for verification commands.

## Development governance

| Plane | Canonical guide |
| --- | --- |
| Authority | [Precedence, approval and rule ownership](governance/authority.md) |
| Workflow | [Risk modes, verification, independent review and STOP_REQUIRED](governance/workflow.md) |
| Enforcement | [Controls and the evidence they produce](governance/enforcement.md) |

## Coding standards

- **METHOD-001** Use descriptive names, braces for control bodies, readable short signatures and logical member order. Keep private helpers after the public contract.
- **METHOD-002** Extract methods, types and callbacks for a distinct responsibility or meaningful reuse. Keep validation and side effects explicit at the owner.
- **METHOD-009** Consume meaningful return values. Avoid discard assignments that hide an unused result, incidental initialization, or unobserved background work.
- **USING-001** Each project owns a `GlobalUsings.cs`. Keep framework and package imports there, with `System` first. Document any necessary file-local alias.
- **NULL-001** Use non-nullable types for required values. Represent absence explicitly. Use an empty collection when it is a valid result.
- **COLL-001** Choose simple typed collections and direct iteration for small data. Document the reason for specialized structures and preserve equality, ordering and concurrency semantics.
- **TYPE-001** Use descriptive identifiers and typed categories, outcomes and configuration where they carry a contract. Keep wire IDs and exit codes stable. Name meaningful technical bounds.
- **ASYNC-001** Use native asynchronous I/O, propagate cancellation, and keep timeout and disposal ownership explicit. Observe completion and failures of started tasks and child processes.
- **ASYNC-006** Closing or cancelling an operation must preserve coherent state and release resources. Coordinate child-process cleanup at the process owner.

Prefer the smallest design that gives the scenario a clear owner. Reuse an existing project boundary or direct implementation when it fits. Add an interface or layer when it expresses a real dependency, a second implementation or a demonstrated testing need.

Use PascalCase for .NET project folders, namespaces, types and constants. Match a top-level focused type to its filename, use camelCase for locals and parameters, and prefix private instance fields with an underscore. Use file-scoped namespaces and the repository's [editor settings](../.editorconfig). Use lowercase slugs for catalog IDs and paths the registry exposes.

## Architecture and contracts

- **ARCH-001** Core owns the catalog and technical contracts. The CLI and console depend on Core. Spectre.Console stays in the console project. The microbenchmark executable owns BenchmarkDotNet. Consumers access actual measurement through its process boundary.
- **ARCH-002** Keep entry points focused on composition and dispatch. Place validation, presentation, measurement and result ownership with the appropriate component.
- **ARCH-003** Add projects, services and interfaces for a concrete architectural reason. Keep isolated workloads feature-local.
- **DTO-001** Use typed records or dedicated models at durable boundaries. Use natural .NET types for implementation details.
- **MAP-001** Perform conversions at the boundary. Reuse an existing mapping when it represents the same contract.

## Structure and reference integrity

- **STRUCT-001** Organize projects and folders by functionality and responsibility. Add hierarchy when it helps locate an active component.
- **REF-001** Check solution paths, imports, project references, names and approved dependency direction after structural changes.
- **REF-005** Check case-sensitive resource paths and build/publish output when ownership or packaging changes.
- **REF-006** Update canonical docs and verification whenever structure, commands, schemas or contracts change.

## Dependencies and configuration

- **CONFIG-001** Add configuration at the approved path for a concrete owning component. Consolidate settings with the owner and validate the effective configuration where it is consumed.
- **CONFIG-002** `global.json` pins the SDK. `Directory.Build.props` owns shared build properties. `Directory.Packages.props` owns package versions, and `NuGet.Config` owns active sources.
- **DEP-001** Use stable exact package versions via Central Package Management. Update consuming entry-point lockfiles with dependency changes. Verify locked restore with the pinned SDK on the supported platforms.
- **DEP-002** Keep package references within their owning project. Check direct and transitive package changes, diagnostics and the Release suite when updating dependencies.
- **SEC-001** Use synthetic fixtures. Keep secrets and private data out of source, tests, logs and published artifacts. Treat imported paths and data as untrusted. Grant only the permissions the active task needs.

## Benchmark engineering

Apply these rules alongside the [measurement guide](MEASUREMENT.md) and [result format](RESULT_FORMAT.md).

| Rule | Requirement |
| --- | --- |
| PERF-001 | Define the workload, baseline, equivalent variants and representative correctness tests before measuring. Name differences in equality, ordering, precision, failure behavior and side effects. |
| PERF-002 | Publish the operation unit, timed boundary, setup and cleanup, parameter values, seed and input identity. Time setup in its own case when it changes the practical cost. |
| PERF-003 | Measure Release builds in a dedicated process, without a debugger or presentation work in the timed path. Keep steady state, cold start, diagnostic and smoke profiles distinct. |
| PERF-004 | Record commit and worktree state, effective SDK/runtime, tool and profile, hardware, OS, workload and dataset identity. Retain supporting raw observations and artifact digests. |
| PERF-005 | Report units, sample count, variability, comparison controls and limitations. Tie conclusions to the observed environment. |
| PERF-006 | Publish observations from completed, reviewed runs with traceable provenance. Identify hypotheses, demonstrations, smoke and incomplete runs by purpose. Fabricated measurements are prohibited. |
| PERF-007 | Shared CI checks correctness and measurement plumbing. Require a calibrated dedicated environment and repeated comparable measurements before enforcing regression thresholds. |
| PERF-008 | Use explicit opt-in, time and resource limits for external fixtures and diagnostic capture. Retain sensitive raw traces or dumps locally. Apply SEC-001 to release artifacts. |
| PERF-009 | Record the rule, file and purpose of any benchmark-specific exception, its isolation boundary and the applicable approval. |

## Verification and review

- **TEST-001** Test changed behavior with representative success, invalid input and failure cases. Add deterministic equivalence tests for each measured variant.
- **TEST-002** Exercise the entry point an assertion describes. Prove CLI contracts through redirected process I/O. Use explicit capabilities and scripted input for console fixtures.
- **TEST-003** Record the stage supported by the evidence, such as build, test, CLI, menu, publish, host startup or actual benchmark. Verify the affected package or resource outside the repository working directory.
Use the [verification and review workflow](governance/workflow.md#verification-and-review) for GATE-001, GATE-002 and GOV-010.

## Documentation and publishing

- **DOC-001** Use English in project documentation and update the owning guide with changed behavior. Link scenarios to source, tests and actual evidence. Keep draft scenarios on the roadmap until implementation.
- **DOC-002** Use the [benchmark template](BENCHMARK_TEMPLATE.md) and preserve exact paths, units and environment context. Keep an ADR when an architectural decision needs a lasting rationale.
- **PUB-001** Verify license and upstream notices, supported commands, branch rules and successful remote checks before an authorized release.
- **PUB-002** Use read-only credentials in validation workflows, pin Actions to full commit SHAs, and keep artifact uploads limited to designated output. Follow PERF-006 for measurement publication.
