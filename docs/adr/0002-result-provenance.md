# 0002 – Result provenance

**Status** Accepted design

## Context

Benchmark summaries depend on workload, runtime, configuration and host conditions. Raw engine output plus stable metadata lets readers check a result and re-run it.

## Decision

Give each measured run a unique identity and an immutable finalized bundle. Preserve raw engine output alongside a versioned manifest, normalized metrics and checksums. Reports read persisted evidence. Keep smoke artifacts in the verification output.

## Consequences

The benchmark preserves environment and source information to reproduce its calculation. Comparisons require compatible units, workloads and environment. ETAP 2 implements the run bundle and worktree fingerprint. User-facing cross-run comparisons and exports follow the [roadmap](../ROADMAP.md).
