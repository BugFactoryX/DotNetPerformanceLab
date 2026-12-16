# ETAP roadmap

Each implementation stage closes with independent review and observed verification evidence under [GOV-010](engineering-guidelines.md#development-governance).

## ETAP 1 – Governance and foundation

The foundation includes the solution, pinned SDK and dependencies, an empty runnable catalog, headless CLI, interactive category browser, a standalone BenchmarkDotNet host, tests and a two-platform CI definition.

## ETAP 2 – First benchmarks

ETAP 2 implements three [benchmark scenarios](BENCHMARK_INDEX.md), a shared Workloads project, functional equivalence tests, out-of-process smoke and standard jobs, and versioned measurement bundles.

## ETAP 3 – Advanced performance engineering

The approved ETAP 3 scope adds seven studies to the existing host and catalog. It covers sequence iteration, dictionary lookup, collection capacity, pooled buffers, stack scratch space, boxing and method invocation. The work uses the existing CLI, console and measurement bundle format. [Benchmark catalog](BENCHMARK_INDEX.md)

## ETAP 4 – Garbage Collection, Async and Concurrency

The approved ETAP 4 scope adds nine studies on object lifetime, large objects, GC modes, async completion, task scheduling, parallel loops, counter contention and channels. [Benchmark catalog](BENCHMARK_INDEX.md)

## ETAP 5 – Runtime & Compilation

The approved ETAP 5 scope adds JIT first use, tiered compilation, Dynamic PGO, SIMD aggregation, method dispatch and deployment comparisons. The shared catalog routes the studies to BenchmarkDotNet or isolated process probes. [Benchmark catalog](BENCHMARK_INDEX.md)

## ETAP 6 – Serialization & Data Processing

The approved ETAP 6 scope adds seven studies on JSON libraries, source-generated metadata, serializer first use, streaming aggregation, UTF-8 processing, file I/O and Protocol Buffers. It includes an isolated trim and Native AOT compatibility probe. [Benchmark catalog](BENCHMARK_INDEX.md)

## Later stages

The proposed ETAP 7 scope is an isolated database fixture and real EF Core integration measurements. Kestrel and controlled HTTP load, environment calibration, durable regression evidence and compatible-run comparison remain candidates for later stages. A foundation release follows verified remote checks and separate release approval.
