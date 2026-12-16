# Coding agent compatibility

[AGENTS.md](../AGENTS.md) is the common entry point. It routes to the [engineering guidelines](engineering-guidelines.md), the [authority plane](governance/authority.md) and the applicable subtree instructions.

| Client entry point | How to load the rules |
| --- | --- |
| Codex | Codex builds a startup chain from the project root through its working directory. At each level it can select `AGENTS.override.md`, `AGENTS.md` or a configured fallback. Read the applicable descendant files when the work crosses into another scope. [Codex discovery](https://learn.chatgpt.com/docs/agent-configuration/agents-md#how-codex-discovers-guidance) |
| Claude Code | The root [CLAUDE.md](../CLAUDE.md) imports AGENTS.md. Apply the same task routing. |
| GitHub Copilot | The [repository instructions](../.github/copilot-instructions.md) point to the same entry point. Confirm that the review surface can read affected local files. |
| Other client | Supply the common entry point and affected ancestor chain explicitly. |

Verify which files a client actually loaded when testing its discovery. Record direct reads and automatic loading as separate observations.
