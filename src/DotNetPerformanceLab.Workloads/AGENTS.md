# Workload instructions

- Keep inputs deterministic and keep presentation, filesystem I/O and engine APIs out of measured methods.
- Preserve the output contract across variants. Follow PERF-001 and PERF-002 for input size, error cases and the timed boundary.
- Use the same workload methods in the benchmark host and demonstrations.
