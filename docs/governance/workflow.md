# Workflow plane

Use the [authority rules](authority.md) and inspect the implementation and applicable constraints before editing. Select the highest applicable risk mode under **GOV-007** and reassess it when scope or evidence changes.

| Mode | Work | Evidence and review |
| --- | --- | --- |
| LIGHT | Reversible local edits with a clear contract. | Confirm scope, exercise the affected behavior and review the change. |
| STANDARD | Ordinary multi-file changes or refactors within the accepted architecture. | Identify affected callers and contracts, record a short implementation approach, run the relevant gates and review the change. Seek a decision at a material ambiguity or scope change. |
| STRICT | Architecture, durable contracts, security, publication or a change that could invalidate recorded performance results. | Record scope, options, impacts and rollback implications. Confirm maintainer scope approval before implementation. Exercise the full applicable gate and obtain independent review and maintainer sign-off before landing. |

Existing approval covers the authorized work. The maintainer owns new architecture decisions, material scope expansions and publication decisions.

## STOP_REQUIRED

**GOV-008** pauses an affected action after inspection confirms a conflict, missing authorization or prerequisite, a protected resource, or a material requirement that the evidence cannot resolve. Record the action, affected path or resource, rule, observed facts, missing evidence and specific decision needed. Continue independent authorized work. Resume the affected action when the authorized owner resolves that blocker.

## Verification and review

- **GATE-001** Run locked restore, Release build and tests, formatter verification, whitespace checks and applicable publish smoke. Verify affected documentation links and commands. The [contribution guide](../../CONTRIBUTING.md#verification) owns the commands.
- **GATE-002** Exercise Windows and Linux when a change crosses a terminal, filesystem, process or build boundary. Record the environment, actual outcome and scope of each check. Local execution, hosted CI and merge policy each have their own evidence.
- **GOV-005** Review the changed paths, dependencies and applicable rules. Record severity, rule, file and line, observed impact and minimum correction. Report gaps in demonstrated behavior.
- **GOV-010** Close implementation ETAPs and STRICT changes with a reviewer independent of the implementer. Give the reviewer the task, affected scope, evidence and known limitations. Fix blocking findings, rerun affected checks and obtain independent re-review.

For benchmark changes, the [measurement guide](../MEASUREMENT.md) and [evidence rules](../engineering-guidelines.md#benchmark-engineering) define the measurement and reporting obligations. Record outcomes before describing them as verified.
