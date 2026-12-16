# Authority plane

[AGENTS.md](../../AGENTS.md) gives the repository invariants and routes to rules by scope. [Architecture decisions](../adr/README.md) record durable boundaries. [Engineering guidelines](../engineering-guidelines.md) own the technical rule IDs and development defaults.

## Precedence and scope

1. Apply platform permissions, protected resources and explicit task authorization. An approval grants the stated action within its stated scope.
2. Apply repository invariants and accepted architecture. Route an intended change to a governing rule or contract to its owner for an explicit decision.
3. Apply relevant directory constraints, then task requirements within the authorized scope. A directory can add local requirements or narrow a constraint. Follow established engineering defaults where the requirements leave discretion.

Client discovery determines which files the agent sees. Repository authority determines who can change a rule and approve an exception. Use the [client instructions](../AGENT_COMPATIBILITY.md) to check discovery and the [workflow](workflow.md#stop_required) to resolve material conflicts.

## Rule ownership

- **GOV-001** Apply the current rules from the first implementation step. Protect approved public contracts and existing work.
- **GOV-002** Record existing deviations with evidence and rule IDs. Fix them within approved scope when the fix preserves authorized behavior.
- **GOV-003** Change governance when a demonstrated need or approved architectural decision requires it.
- **GOV-006** Resolve violations at the rule owner. Support a rule change with engineering rationale and explicit maintainer approval for any change of authority.
- **GOV-009** Keep each rule at one canonical owner. Use local instructions and client adapters for routing and genuine scope-specific requirements.

The [GitHub guide](../../.github/GITHUB_GUIDE.md) describes the separate maintainer decisions for local Git mutations, publication and release. A review finding or a successful test run is evidence for a decision.
