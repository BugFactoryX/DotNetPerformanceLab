# Contributing

Work in the approved ETAP. Open the [agent instructions](AGENTS.md) for the affected paths and use the [engineering guidelines](docs/engineering-guidelines.md) to identify the relevant rules. Describe the affected behavior, scope and verification in the review request.

## Verification

Install the SDK from [global.json](global.json) and PowerShell 7.4 or newer. From the repository root run:

```powershell
pwsh -NoProfile -File ./eng/verify.ps1
```

The script runs locked restore, Release build and tests, formatting, whitespace and Markdown link checks, and publish smoke for the CLI, console and microbenchmark host. The whitespace check covers staged changes and current text files, including untracked source. The [documentation check](eng/verify-docs.ps1) checks repository-relative inline links and Markdown headings. The smoke checks launch the published applications from a separate working directory. Find TRX files under `artifacts/test-results/`, app outputs under `artifacts/publish/`, and the smoke summary under `artifacts/verification/`.

When package versions change, intentionally refresh the affected lockfiles with `dotnet restore DotNetPerformanceLab.slnx --force-evaluate`, then repeat the locked gate. For documentation changes, verify links, paths, command examples and packaging claims as applicable.

Review the whole change, including new files before the initial commit. Attach observed command results and disclose environment-specific checks still pending. Follow [verification and review](docs/engineering-guidelines.md#verification-and-review) for independent ETAP review and the [GitHub guide](.github/GITHUB_GUIDE.md) for authorized publication.
