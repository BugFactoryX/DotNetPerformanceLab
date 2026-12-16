# DotNetPerformanceLab agent instructions

DotNetPerformanceLab is a .NET performance lab with a shared benchmark catalog, a headless CLI and an interactive console. Use English for project code, application text and documentation. Use the requested language for task reports.

## Invariants

- Work within explicit scope and applicable platform permissions. Preserve existing work, benchmark behavior, CLI contracts and recorded evidence unless a change is approved.
- Keep DesignPatterns read-only. Work only in authorized repositories and environments. Check the owner and consumers before adding configuration.
- Obtain explicit authorization for staging, commits, pushes, Git settings, hosted settings and destructive Git operations. Release and artifact publication require their own authorization.
- Protect credentials and private data. Use the [benchmark evidence rules](docs/engineering-guidelines.md#benchmark-engineering) for every performance claim.
- Keep the frontends and measured processes isolated. Follow the [execution boundary ADR](docs/adr/0001-execution-boundaries.md) and the [result provenance ADR](docs/adr/0002-result-provenance.md).

## Task routing

Read the applicable ancestor instructions for each affected path, including both ends of a move. Open the references that govern the change.

| Work | Read |
| --- | --- |
| C# and namespace changes | [Coding standards](docs/engineering-guidelines.md#coding-standards) and [structure](docs/engineering-guidelines.md#structure-and-reference-integrity) |
| Project boundaries and packages | [Architecture](docs/ARCHITECTURE.md) and [dependency and configuration rules](docs/engineering-guidelines.md#dependencies-and-configuration) |
| CLI and terminal behavior | [CLI scope](src/DotNetPerformanceLab.Cli/AGENTS.md) and [console scope](src/DotNetPerformanceLab.Console/AGENTS.md) |
| Measurement and evidence | [Benchmark scope](benchmarks/AGENTS.md) and [benchmark engineering](docs/engineering-guidelines.md#benchmark-engineering) |
| Testing, CI and review | [Test scope](tests/AGENTS.md), [workflow](docs/governance/workflow.md) and [enforcement](docs/governance/enforcement.md) |
| Rule ownership or authorization | [Authority plane](docs/governance/authority.md) and [GitHub guide](.github/GITHUB_GUIDE.md) |

Select LIGHT, STANDARD or STRICT using the [workflow](docs/governance/workflow.md). Run applicable [contribution checks](CONTRIBUTING.md#verification), keep documentation aligned and record observed outcomes.

## STOP_REQUIRED

Pause the affected action at an unresolved authorization, material requirement, architecture conflict or essential blocker. Record the path, governing rule, observed facts, missing evidence and required decision under [GOV-008](docs/governance/workflow.md#stop_required). Continue independent authorized work.
