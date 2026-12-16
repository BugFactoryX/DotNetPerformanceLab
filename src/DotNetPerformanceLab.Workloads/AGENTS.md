# Workload instructions

- Keep inputs deterministic and keep presentation and engine APIs out of measured methods. Limit filesystem I/O to workloads that explicitly study I/O, with fixture lifetime and caching conditions documented.
- Preserve the output contract across variants. Follow PERF-001 and PERF-002 for input size, error cases and the timed boundary.
- Use the same workload methods in the benchmark host and demonstrations.
