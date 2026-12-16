# Benchmark catalog

| Category | ID | Study |
| --- | --- | --- |
| Collections & Algorithms | `collections.membership` | [List versus HashSet membership](benchmarks/collections/membership/README.md) |
| Memory & Allocation | `memory.segment-parse` | [Delimited integer parsing](benchmarks/memory/segment-parse/README.md) |
| Strings & Text Processing | `text.compose` | [String construction](benchmarks/text/compose/README.md) |
| Collections & Algorithms | `collections.linq-loops` | [Sequence iteration and LINQ](benchmarks/collections/linq-loops/README.md) |
| Collections & Algorithms | `collections.dictionary-lookup` | [Dictionary, FrozenDictionary and ImmutableDictionary](benchmarks/collections/dictionary-lookup/README.md) |
| Collections & Algorithms | `collections.capacity` | [Collection capacity and growth](benchmarks/collections/capacity/README.md) |
| Memory & Allocation | `memory.array-pool` | [Array allocation and pooled buffers](benchmarks/memory/array-pool/README.md) |
| Memory & Allocation | `memory.stack-buffer` | [Heap arrays, spans and stack scratch buffers](benchmarks/memory/stack-buffer/README.md) |
| Memory & Allocation | `memory.boxing` | [Boxing and typed value processing](benchmarks/memory/boxing/README.md) |
| Runtime & Compilation | `runtime.invocation` | [Reflection, delegates and compiled expressions](benchmarks/runtime/invocation/README.md) |
| Garbage Collection | `gc.allocation-lifetime` | [Allocation pressure and object lifetime](benchmarks/gc/allocation-lifetime/README.md) |
| Garbage Collection | `gc.large-object-heap` | [Large object heap and buffer reuse](benchmarks/gc/large-object-heap/README.md) |
| Garbage Collection | `gc.collector-mode` | [Workstation and Server garbage collection](benchmarks/gc/collector-mode/README.md) |
| Async & Concurrency | `concurrency.task-valuetask` | [Task and ValueTask completion](benchmarks/concurrency/task-valuetask/README.md) |
| Async & Concurrency | `concurrency.await-overhead` | [Async and await wrapper overhead](benchmarks/concurrency/await-overhead/README.md) |
| Async & Concurrency | `concurrency.task-scheduling` | [Sequential and concurrent task scheduling](benchmarks/concurrency/task-scheduling/README.md) |
| Async & Concurrency | `concurrency.parallel-loops` | [Sequential and parallel loops](benchmarks/concurrency/parallel-loops/README.md) |
| Async & Concurrency | `concurrency.counter-contention` | [Lock and Interlocked under contention](benchmarks/concurrency/counter-contention/README.md) |
| Async & Concurrency | `concurrency.channels` | [Bounded and unbounded channel pipelines](benchmarks/concurrency/channels/README.md) |
| Runtime & Compilation | `runtime.jit-first-use` | [First JIT use and warming](benchmarks/runtime/jit-first-use/README.md) |
| Runtime & Compilation | `runtime.tiered-compilation` | [Tiered compilation steady state](benchmarks/runtime/tiered-compilation/README.md) |
| Runtime & Compilation | `runtime.dynamic-pgo` | [Dynamic PGO and receiver shape](benchmarks/runtime/dynamic-pgo/README.md) |
| Runtime & Compilation | `runtime.simd` | [Scalar and SIMD aggregation](benchmarks/runtime/simd/README.md) |
| Runtime & Compilation | `runtime.method-dispatch` | [Method dispatch and inlining](benchmarks/runtime/method-dispatch/README.md) |
| Runtime & Compilation | `runtime.deployment` | [JIT, ReadyToRun and Native AOT deployment](benchmarks/runtime/deployment/README.md) |
| Serialization & Data Processing | `serialization.json-libraries` | [System.Text.Json and Newtonsoft.Json](benchmarks/serialization/json-libraries/README.md) |
| Serialization & Data Processing | `serialization.source-generation` | [Reflection and source-generated JSON](benchmarks/serialization/source-generation/README.md) |
| Serialization & Data Processing | `serialization.json-first-use` | [First use of JSON serializers](benchmarks/serialization/json-first-use/README.md) |
| Serialization & Data Processing | `serialization.streaming` | [Buffered and streaming JSON aggregation](benchmarks/serialization/streaming/README.md) |
| Serialization & Data Processing | `serialization.utf8` | [UTF-16 strings and UTF-8 buffers](benchmarks/serialization/utf8/README.md) |
| Serialization & Data Processing | `serialization.file-io` | [Sequential file and stream I/O](benchmarks/serialization/file-io/README.md) |
| Serialization & Data Processing | `serialization.json-binary` | [JSON and Protocol Buffers](benchmarks/serialization/json-binary/README.md) |

Use the [CLI or console](GETTING_STARTED.md) to browse the current registry, open guides, run demonstrations and generate measurement bundles.
