# Enforcement plane

The [authority rules](authority.md) define permitted actions. A sandbox and credentials control access when the execution environment supplies them. The repository provides reproducible checks. GitHub merge rules take effect when the maintainer configures them. Agent Markdown supplies instructions and context.

| Control or check | What it exercises | Evidence |
| --- | --- | --- |
| Runtime sandbox and approval policy | Access to files, network and protected operations for the current tool session | The session's permissions and actual tool outcome |
| Pinned SDK, central package versions and lockfiles | Toolchain and dependency resolution | Successful locked restore and Release build on the claimed platform |
| Compiler, formatter and xUnit | Compilation, nullable diagnostics, formatting and covered workload, terminal, process and artifact contracts | Build and formatter results and TRX |
| Whitespace and Markdown checks | Changes, repository-relative links and heading anchors | Local verification output |
| Published application smoke | Executable startup, catalogs, packaged reference paths, measured case counts and bundle checksums | Smoke report and per-run evidence |
| GitHub Actions | The repository verification script on the declared runner matrix | The workflow definition and, once run, its actual checks and artifacts |
| Protected branches and reviews | Remote merge restrictions and approval | Observed maintainer settings and recorded decisions |

**GOV-004** Add enforcement tooling only for a named need within approved scope. Document the control it implements. Use the existing [verification script](../../eng/verify.ps1) and [CI workflow](../../.github/workflows/ci.yml) first. Independent review handles whether a change is justified, whether claims match evidence and whether a context-sensitive rule applies.
