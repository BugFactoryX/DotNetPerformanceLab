# Benchmark catalog

The shared registry exposes 32 implemented scenarios across seven active categories. The interactive menu and headless CLI list the same registrations. Use the guide for each workload's variants, environment, measured results and evidence bundle.

## Collections & Algorithms

| Benchmark | Study | Status |
| --- | --- | --- |
| [List versus HashSet membership](benchmarks/collections/membership/README.md) · `collections.membership` | Measure single and batched lookups plus collection construction. | Implemented |
| [Sequence iteration and LINQ](benchmarks/collections/linq-loops/README.md) · `collections.linq-loops` | Compare loops and LINQ for filtering, projection and aggregation. | Implemented |
| [Dictionary, FrozenDictionary and ImmutableDictionary](benchmarks/collections/dictionary-lookup/README.md) · `collections.dictionary-lookup` | Compare mutable, frozen and immutable lookups and their setup costs. | Implemented |
| [Collection capacity and growth](benchmarks/collections/capacity/README.md) · `collections.capacity` | Measure default growth and presized list and dictionary construction. | Implemented |

## Memory & Allocation

| Benchmark | Study | Status |
| --- | --- | --- |
| [Delimited integer parsing](benchmarks/memory/segment-parse/README.md) · `memory.segment-parse` | Parse delimited integers using Split, Substring and spans. | Implemented |
| [Array allocation and pooled buffers](benchmarks/memory/array-pool/README.md) · `memory.array-pool` | Compare new and rented buffers for creation, reuse and return. | Implemented |
| [Heap arrays, spans and stack scratch buffers](benchmarks/memory/stack-buffer/README.md) · `memory.stack-buffer` | Compare heap arrays and bounded stack scratch space. | Implemented |
| [Boxing and typed value processing](benchmarks/memory/boxing/README.md) · `memory.boxing` | Measure boxing and value processing through typed and interface paths. | Implemented |

## Strings & Text Processing

| Benchmark | Study | Status |
| --- | --- | --- |
| [String construction](benchmarks/text/compose/README.md) · `text.compose` | Compare concatenation, interpolation and StringBuilder across text workloads. | Implemented |

## Garbage Collection

| Benchmark | Study | Status |
| --- | --- | --- |
| [Allocation pressure and object lifetime](benchmarks/gc/allocation-lifetime/README.md) · `gc.allocation-lifetime` | Vary object allocation and retention lifetime. | Implemented |
| [Large object heap and buffer reuse](benchmarks/gc/large-object-heap/README.md) · `gc.large-object-heap` | Compare fresh and pooled buffers around the large-object threshold. | Implemented |
| [Workstation and Server garbage collection](benchmarks/gc/collector-mode/README.md) · `gc.collector-mode` | Compare the same workload in Workstation and Server GC. | Implemented |

## Async & Concurrency

| Benchmark | Study | Status |
| --- | --- | --- |
| [Task and ValueTask completion](benchmarks/concurrency/task-valuetask/README.md) · `concurrency.task-valuetask` | Compare completed and suspended Task and ValueTask paths. | Implemented |
| [Async and await wrapper overhead](benchmarks/concurrency/await-overhead/README.md) · `concurrency.await-overhead` | Measure direct returns and async wrappers. | Implemented |
| [Sequential and concurrent task scheduling](benchmarks/concurrency/task-scheduling/README.md) · `concurrency.task-scheduling` | Compare sequential, unbounded and bounded work scheduling. | Implemented |
| [Sequential and parallel loops](benchmarks/concurrency/parallel-loops/README.md) · `concurrency.parallel-loops` | Compare sequential, parallel and asynchronous loops. | Implemented |
| [Lock and Interlocked under contention](benchmarks/concurrency/counter-contention/README.md) · `concurrency.counter-contention` | Compare lock and Interlocked under contention. | Implemented |
| [Bounded and unbounded channel pipelines](benchmarks/concurrency/channels/README.md) · `concurrency.channels` | Compare bounded and unbounded channel pipelines. | Implemented |

## Runtime & Compilation

| Benchmark | Study | Status |
| --- | --- | --- |
| [Reflection, delegates and compiled expressions](benchmarks/runtime/invocation/README.md) · `runtime.invocation` | Separate method discovery and invocation via reflection, delegates and compiled expressions. | Implemented |
| [First JIT use and warming](benchmarks/runtime/jit-first-use/README.md) · `runtime.jit-first-use` | Measure first and subsequent use in fresh runtime probes. | Implemented |
| [Tiered compilation steady state](benchmarks/runtime/tiered-compilation/README.md) · `runtime.tiered-compilation` | Compare warmed execution with tiered compilation enabled and disabled. | Implemented |
| [Dynamic PGO and receiver shape](benchmarks/runtime/dynamic-pgo/README.md) · `runtime.dynamic-pgo` | Measure how Dynamic PGO responds to receiver shape. | Implemented |
| [Scalar and SIMD aggregation](benchmarks/runtime/simd/README.md) · `runtime.simd` | Compare scalar, portable-vector and fixed-width integer aggregation. | Implemented |
| [Method dispatch and inlining](benchmarks/runtime/method-dispatch/README.md) · `runtime.method-dispatch` | Study dispatch paths and inlining within a fixed JIT configuration. | Implemented |
| [JIT, ReadyToRun and Native AOT deployment](benchmarks/runtime/deployment/README.md) · `runtime.deployment` | Compare startup and warmed execution across supported deployment modes. | Implemented |

## Serialization & Data Processing

| Benchmark | Study | Status |
| --- | --- | --- |
| [System.Text.Json and Newtonsoft.Json](benchmarks/serialization/json-libraries/README.md) · `serialization.json-libraries` | Compare System.Text.Json and Newtonsoft.Json with matching DTO contracts. | Implemented |
| [Reflection and source-generated JSON](benchmarks/serialization/source-generation/README.md) · `serialization.source-generation` | Compare reflection and generated JSON metadata during steady-state use. | Implemented |
| [First use of JSON serializers](benchmarks/serialization/json-first-use/README.md) · `serialization.json-first-use` | Record first serializer use and probe trimming and Native AOT compatibility. | Implemented |
| [Buffered and streaming JSON aggregation](benchmarks/serialization/streaming/README.md) · `serialization.streaming` | Compare full-document and incremental JSON aggregation. | Implemented |
| [UTF-16 strings and UTF-8 buffers](benchmarks/serialization/utf8/README.md) · `serialization.utf8` | Measure equivalent string and UTF-8 paths on ASCII and Unicode data. | Implemented |
| [Sequential file and stream I/O](benchmarks/serialization/file-io/README.md) · `serialization.file-io` | Measure sequential stream I/O over a cached filesystem workload. | Implemented |
| [JSON and Protocol Buffers](benchmarks/serialization/json-binary/README.md) · `serialization.json-binary` | Compare JSON and Protocol Buffers time, allocation and payload size. | Implemented |

## Roadmap categories

The registry reserves Database & EF Core, ASP.NET Core Performance, and Diagnostics & Observability. Each currently reports zero scenarios. Existing runtime studies provide diagnostics alongside their measurements. [Roadmap](ROADMAP.md)

[Getting started](GETTING_STARTED.md) shows how to browse the catalog, open guides and generate run bundles.
