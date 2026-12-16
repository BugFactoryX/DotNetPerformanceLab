#requires -Version 7.4

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true

function Assert-RepositoryWhitespace {
    $PSNativeCommandUseErrorActionPreference = $false
    git --no-optional-locks grep --untracked -I --line-number -E '[[:blank:]]+[[:cntrl:]]?$'
    if ($LASTEXITCODE -eq 0) {
        throw 'Trailing whitespace was found in the worktree.'
    }

    if ($LASTEXITCODE -ne 1) {
        throw "The worktree whitespace check failed with Git exit code $LASTEXITCODE."
    }
}

function Assert-BundleChecksums([string]$Directory) {
    $checksums = @(Get-Content -LiteralPath (Join-Path $Directory 'checksums.sha256'))
    $fileCount = @(Get-ChildItem -LiteralPath $Directory -File -Recurse).Count
    if ($checksums.Count -eq 0 -or $checksums.Count -ne ($fileCount - 1)) {
        throw "The checksum list does not cover the smoke bundle at $Directory."
    }

    foreach ($line in $checksums) {
        $digest, $relativePath = $line -split '  ', 2
        if ($digest -notmatch '^[a-f0-9]{64}$' -or
            (Get-FileHash -LiteralPath (Join-Path $Directory $relativePath) -Algorithm SHA256).Hash -ne $digest) {
            throw "Invalid checksum for $relativePath in $Directory."
        }
    }
}

$repositoryRoot = Split-Path -Parent $PSScriptRoot
$artifactRoot = Join-Path $repositoryRoot 'artifacts'
$publishRoot = Join-Path $artifactRoot 'publish'
$verificationRoot = Join-Path $artifactRoot 'verification'
$testResults = Join-Path $artifactRoot 'test-results'
$smokeDirectory = Join-Path $verificationRoot 'working directory'
$previousEncoding = [Console]::OutputEncoding
[Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)

Push-Location -LiteralPath $repositoryRoot
try {
    dotnet restore DotNetPerformanceLab.slnx --locked-mode --configfile NuGet.Config
    dotnet build DotNetPerformanceLab.slnx -c Release --no-restore
    dotnet test DotNetPerformanceLab.slnx -c Release --no-build --logger trx --results-directory $testResults
    dotnet format DotNetPerformanceLab.slnx --verify-no-changes --no-restore
    git --no-optional-locks diff --check
    git --no-optional-locks diff --cached --check
    Assert-RepositoryWhitespace
    & (Join-Path $PSScriptRoot 'verify-docs.ps1')

    $cliPublish = Join-Path $publishRoot 'cli'
    $consolePublish = Join-Path $publishRoot 'console'
    $microPublish = Join-Path $publishRoot 'micro'
    dotnet publish src/DotNetPerformanceLab.Cli -c Release --no-build -o $cliPublish
    dotnet publish src/DotNetPerformanceLab.Console -c Release --no-build -o $consolePublish
    dotnet publish benchmarks/DotNetPerformanceLab.Benchmarks.Micro -c Release --no-build -o $microPublish

    New-Item -ItemType Directory -Force -Path $smokeDirectory | Out-Null
    $sdk = dotnet --version
    Push-Location -LiteralPath $smokeDirectory
    try {
        $catalog = dotnet (Join-Path $cliPublish 'DotNetPerformanceLab.Cli.dll') list --format json |
            ConvertFrom-Json -NoEnumerate
        $categories = dotnet (Join-Path $cliPublish 'DotNetPerformanceLab.Cli.dll') categories --format json |
            ConvertFrom-Json -NoEnumerate
        $consoleList = dotnet (Join-Path $consolePublish 'DotNetPerformanceLab.Console.dll') --list
        $microInfo = dotnet (Join-Path $microPublish 'DotNetPerformanceLab.Benchmarks.Micro.dll') --info |
            ConvertFrom-Json
        $capabilities = dotnet (Join-Path $microPublish 'DotNetPerformanceLab.Benchmarks.Micro.dll') --runtime-capabilities |
            ConvertFrom-Json
        $simdSmokeCases = 1 + [int]$capabilities.numericsVector + [int]$capabilities.vector128 + [int]$capabilities.vector256

        $expectedSmokeCases = @{
            'collections.membership' = 6
            'memory.segment-parse' = 3
            'text.compose' = 8
            'collections.linq-loops' = 9
            'collections.dictionary-lookup' = 9
            'collections.capacity' = 4
            'memory.array-pool' = 4
            'memory.stack-buffer' = 3
            'memory.boxing' = 4
            'runtime.invocation' = 9
            'gc.allocation-lifetime' = 3
            'gc.large-object-heap' = 2
            'gc.collector-mode' = 2
            'concurrency.task-valuetask' = 4
            'concurrency.await-overhead' = 5
            'concurrency.task-scheduling' = 6
            'concurrency.parallel-loops' = 4
            'concurrency.counter-contention' = 2
            'concurrency.channels' = 2
            'runtime.jit-first-use' = 6
            'runtime.tiered-compilation' = 2
            'runtime.dynamic-pgo' = 4
            'runtime.simd' = $simdSmokeCases
            'runtime.method-dispatch' = 7
            'runtime.deployment' = 3
            'serialization.json-libraries' = 4
            'serialization.source-generation' = 4
            'serialization.json-first-use' = 4
            'serialization.streaming' = 5
            'serialization.utf8' = 7
            'serialization.file-io' = 10
            'serialization.json-binary' = 4
        }
        if ($catalog -isnot [array] -or $catalog.Count -ne $expectedSmokeCases.Count -or $categories.Count -ne 10) {
            throw 'The published CLI did not expose the expected benchmark catalog.'
        }

        if ($consoleList.Count -ne $categories.Count -or
            $consoleList[0] -ne 'Collections & Algorithms  (4 registered)' -or
            ($consoleList -join "`n").Contains([char]27)) {
            throw 'The published console did not emit plain category output.'
        }

        if ($microInfo.engine -ne 'BenchmarkDotNet' -or
            $microInfo.targetFramework -ne 'net10.0' -or $microInfo.registeredBenchmarks -ne $catalog.Count) {
            throw 'The published microbenchmark host did not report the expected toolchain and catalog.'
        }

        $benchmarkSmoke = foreach ($benchmark in $catalog) {
            $cliAssembly = Join-Path $cliPublish 'DotNetPerformanceLab.Cli.dll'
            $guide = dotnet $cliAssembly docs $benchmark.id
            $consoleGuide = Join-Path $consolePublish ([IO.Path]::GetRelativePath($cliPublish, $guide))
            & (Join-Path $PSScriptRoot 'verify-docs.ps1') -Guide $guide, $consoleGuide

            $run = dotnet $cliAssembly run $benchmark.id --profile smoke --workspace $repositoryRoot |
                ConvertFrom-Json
            $manifest = Get-Content -Raw -LiteralPath (Join-Path $run.artifactDirectory 'manifest.json') |
                ConvertFrom-Json
            $results = Get-Content -Raw -LiteralPath (Join-Path $run.artifactDirectory 'results.json') |
                ConvertFrom-Json
            if ($run.status -ne 'completed' -or $manifest.profile -ne 'smoke' -or
                $manifest.benchmarkId -ne $benchmark.id -or $manifest.source.sha256 -notmatch '^[a-f0-9]{64}$' -or
                $manifest.source.sha256 -cne $manifest.sourceSha256AfterRun -or
                $results.metrics.Count -ne $expectedSmokeCases[$benchmark.id] -or $results.metrics.Samples -contains 0) {
                throw "Invalid benchmark smoke bundle for $($benchmark.id)."
            }

            Assert-BundleChecksums $run.artifactDirectory
            if ($benchmark.id -eq 'gc.collector-mode') {
                $runtimeLog = Get-Content -Raw -LiteralPath (Join-Path $run.artifactDirectory 'raw/process.stdout.log')
                if ($runtimeLog -notmatch 'ETAP4-Runtime [^\r\n]* gc=Workstation ' -or
                    $runtimeLog -notmatch 'ETAP4-Runtime [^\r\n]* gc=Server ') {
                    throw 'The benchmark child processes did not confirm both GC modes.'
                }
            }

            if ($benchmark.id -in @('runtime.jit-first-use', 'runtime.deployment', 'serialization.json-first-use')) {
                $observationPath = Join-Path $run.artifactDirectory 'raw/runtime-process/observations.json'
                $processEvidence = Get-Content -Raw -LiteralPath $observationPath | ConvertFrom-Json
                if ($processEvidence.cases.Count -ne $results.metrics.Count -or
                    $manifest.environment.processMeasurement -notin @('FirstUse', 'Deployment', 'JsonFirstUse')) {
                    throw "Missing child process measurements for $($benchmark.id)."
                }

                "Runtime process smoke passed for $($benchmark.id) with $($results.metrics.Count) measured cases."
            }
            else {
                "BenchmarkDotNet smoke passed for $($benchmark.id) with $($results.metrics.Count) measured cases."
            }
        }

        @(
            "SDK $sdk"
            "CLI smoke passed with $($categories.Count) categories and $($catalog.Count) registered benchmarks."
            'Console smoke passed with plain category output.'
            "Microbenchmark host smoke passed with BenchmarkDotNet $($microInfo.engineVersion) targeting $($microInfo.targetFramework)."
            $benchmarkSmoke
        ) | Tee-Object -FilePath (Join-Path $verificationRoot 'smoke.txt')
    }
    finally {
        Pop-Location
    }
}
finally {
    Pop-Location
    [Console]::OutputEncoding = $previousEncoding
}
