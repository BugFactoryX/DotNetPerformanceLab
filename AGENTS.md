# DotNetPerformanceLab agent instructions

DotNetPerformanceLab is an educational .NET performance lab. Write source, comments, CLI output and project documentation in English. Use the language requested for task reports.

## Rule precedence

Apply platform limits and explicit task authorization first, then the repository's hard rules and approved architecture. Follow the [engineering guidelines](docs/engineering-guidelines.md) and each applicable directory's instructions within that scope.

## Task routing

Open the instruction chain from the root to every affected path before implementation or review. Check both ends of a move. Open linked rules explicitly when the client does not load them.

| Work | Read |
| --- | --- |
| C# and namespace changes | [Coding standards](docs/engineering-guidelines.md#coding-standards) and [structure](docs/engineering-guidelines.md#structure-and-reference-integrity) |
| Project boundaries and packages | [Architecture](docs/ARCHITECTURE.md) and [dependency and configuration rules](docs/engineering-guidelines.md#dependencies-and-configuration) |
| CLI and terminal behavior | [CLI scope](src/DotNetPerformanceLab.Cli/AGENTS.md) and [console scope](src/DotNetPerformanceLab.Console/AGENTS.md) |
| Measurement and evidence | [Benchmark scope](benchmarks/AGENTS.md) and [benchmark engineering](docs/engineering-guidelines.md#benchmark-engineering) |
| Testing, CI and review | [Test scope](tests/AGENTS.md) and [verification and review](docs/engineering-guidelines.md#verification-and-review) |
| Documentation and publishing | [Documentation and publishing](docs/engineering-guidelines.md#documentation-and-publishing) |

Use the [risk-based workflow](docs/engineering-guidelines.md#development-governance). The [contribution guide](CONTRIBUTING.md) owns the local verification commands.

## Hard rules

- Inspect the worktree and affected paths before editing. Preserve existing work and public contracts within the approved ETAP.
- Keep DesignPatterns read-only. Work within the authorized repositories and environments. Check the owner, consumers and approved path before adding configuration.
- Obtain explicit authorization for staging, commits, pushes, Git settings, hosted repository settings and destructive Git operations. Treat release and artifact publication as separate actions.
- Protect credentials and private data. Use the [benchmark evidence rules](docs/engineering-guidelines.md#benchmark-engineering) for every performance claim.
- Keep canonical documentation aligned with the implementation. Record the checks that ran and their observed outcomes.

## STOP_REQUIRED

Pause the affected action when an authorization, material requirement, architectural boundary or prerequisite remains unresolved after checking the task and source. Report the affected path, governing rule, observed evidence and decision needed under GOV-008. Continue independent work within scope.
