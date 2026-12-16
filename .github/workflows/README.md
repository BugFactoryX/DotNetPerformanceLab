# GitHub Actions CI

The [CI workflow](ci.yml) uses hosted Windows 2025 and Ubuntu 24.04 runners. It pins the SDK with `global.json` and runs the same [verification script](../../eng/verify.ps1) used locally.

| Check | Evidence |
| --- | --- |
| Locked restore and Release build | Actual resolved graph and successful compilation |
| Unit and process tests | TRX results and console logs |
| Formatting, whitespace and docs | Formatter result, Git checks and verification of relative Markdown links and headings |
| Publish smoke | CLI JSON, console text, lesson links and .NET 10 host metadata from outside the repository working directory |
| Benchmark smoke | BenchmarkDotNet Dry jobs and standalone child-process smoke runs, with verified measured-case counts and bundle checksums |
| Artifacts | Scoped test, publish and smoke output, retained for 14 days |

Resolve the first failed step before classifying a run. Shared runner output verifies functionality. Performance criteria follow [PERF-007](../../docs/engineering-guidelines.md#benchmark-engineering).
