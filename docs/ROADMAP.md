# ETAP roadmap

Each implementation stage closes with independent review and observed verification evidence under [GOV-010](governance/workflow.md#verification-and-review).

## Implemented

| Stage | Delivered work |
| --- | --- |
| ETAP 1 · Foundation | Solution, pinned toolchain, shared catalog infrastructure, CLI, interactive console, standalone host, tests and a two-platform CI definition |
| ETAP 2 · Core benchmarks | Three collection, parsing and string scenarios, shared workloads and versioned measurement bundles |
| ETAP 3 · Advanced performance | Seven studies on iteration, dictionaries, capacity, buffers, boxing and invocation |
| ETAP 4 · GC, async and concurrency | Nine studies on lifetime, large objects, GC modes, async completion, scheduling, parallel loops, contention and channels |
| ETAP 5 · Runtime and compilation | Six studies on JIT first use, tiering, Dynamic PGO, SIMD, dispatch and deployment, with isolated probes where applicable |
| ETAP 6 · Serialization and data processing | Seven studies on JSON libraries, source generation, first use, streaming, UTF-8, file I/O and Protobuf, with trim and Native AOT probes |
| Repository refinement | Validated console result previews, clearer access failures and public-facing catalog, navigation and governance documentation |

[Browse the 32 measured scenarios](BENCHMARK_INDEX.md).

## Proposed next work

ETAP 7 proposes an isolated database fixture and EF Core integration measurements. Kestrel and controlled HTTP load, dedicated diagnostics studies, environment calibration and compatible-run comparison remain candidates. Public repository and release actions follow maintainer authorization and observed remote checks. [GitHub guide](../.github/GITHUB_GUIDE.md)
