# Artifacts and result format

The lab writes measurement and verification output under the ignored `artifacts/` directory.

| Path | Content |
| --- | --- |
| `artifacts/test-results/` | Release test TRX files |
| `artifacts/publish/{cli,console,micro}/` | Framework-dependent app output |
| `artifacts/verification/smoke.txt` | CLI, console, published guide, BenchmarkDotNet and child-process smoke checks |
| `artifacts/runtime-publications/` | Separate local build and publish outputs for deployment experiments |
| `artifacts/json-publications/` | Trimmed and Native AOT build and publish outputs for the generated JSON compatibility probe |

## Measurement bundle

Standard runs use `artifacts/runs/<run-id>/`, and smoke runs use `artifacts/verification/benchmarks/<run-id>/`. The launcher finalizes a pending directory on the same volume. It briefly retries Windows access and sharing errors during the final rename. A rename that still fails returns the pending directory and reports the error. A failed, timed-out or cancelled run retains its status and available diagnostic evidence. The two profiles share the bundle schema.

| File | Content |
| --- | --- |
| `manifest.json` | Run ID, scenario data recipe, profile, start and end UTC, outcome, environment and source fingerprint. |
| `results.json` | Numeric rows with parameters, operation unit, warmup and actual iteration counts, retained samples, mean, median, error, standard deviation, baseline mean ratio, allocated bytes and GC collections per 1,000 operations. |
| `raw/` | Native BenchmarkDotNet reports or child-process observations, plus captured runner output and applicable diagnostics. |
| `report.md` | Human-readable metrics rendered from the result bundle. |
| `checksums.sha256` | SHA-256 per bundle file, excluding the checksum list itself. |

The source identifier hashes the concatenated UTF-8 records `relative-path + NUL + lowercase SHA-256(file bytes) + LF` in ordinal path order. Inputs are the workspace's tracked and nonignored untracked C# sources, project and lock files in `src/` and `benchmarks/`, plus root build and package configuration and solution. The manifest includes the file digests and verifies the source identity across successful measurements. An unborn Git branch is recorded with a null commit.

The normalized ratio is a row's mean divided by the matching baseline mean. The native BenchmarkDotNet ratio has its own estimator. Report missing values as unavailable and interpret rates within the declared operation unit. Read guide results against their recorded run ID and source digest. A later source digest can describe a presentation or reporting change. See [the provenance ADR](adr/0002-result-provenance.md).

First-use and deployment bundles declare `environment.processMeasurement`. Their primary evidence in `raw/runtime-process/observations.json` contains independent samples, timed operation counts, and available managed allocation, GC, CPU and working-set observations. The first-launch deployment row has one sample per variant and therefore has no dispersion estimate. The publication evidence records each variant's PASS, FAIL or NOT SUPPORTED result, file counts, sizes and SHA-256 values. JIT disassembly and separate SIMD CPU measurements have designated raw subdirectories.

JSON first-use bundles include per-launch probe transcripts and canonical input documents. The standard profile records trimmed and Native AOT publish logs and capability checks in `raw/json-compatibility/`. Standard streaming bundles store separate process-level working-set samples, CPU observations and the input in `raw/streaming-diagnostics/`.
