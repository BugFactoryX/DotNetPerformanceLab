# Coding agent compatibility

[AGENTS.md](../AGENTS.md) is the common entry point. The root file routes tasks to the [engineering guidelines](engineering-guidelines.md) and to the applicable CLI, console, benchmark and test scopes.

| Client entry point | How to load the rules |
| --- | --- |
| AGENTS.md-aware client | Start at the repository root. Read each descendant AGENTS.md that applies to any affected path. |
| Claude Code | The root [CLAUDE.md](../CLAUDE.md) imports AGENTS.md. Apply the same task routing. |
| GitHub Copilot | The [repository instructions](../.github/copilot-instructions.md) point to the same entry point. Confirm that the review surface can read affected local files. |
| Other client | Supply the common entry point and affected ancestor chain explicitly. |

Review the loaded files when validating a client's discovery. Compare the root, console and test scopes with the instructions available to that client. Record direct reads and automatic loading as separate observations.
