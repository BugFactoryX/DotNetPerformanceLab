#requires -Version 7.4

param([string[]]$Guide)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true

function Read-MarkdownBody([string]$Path) {
    $markdown = [IO.File]::ReadAllText($Path)
    return [regex]::Replace($markdown, '(?ms)^ {0,3}(\x60{3,}|~{3,})[^\n]*\n.*?^ {0,3}\1[ \t]*\r?$', '')
}

function Test-MarkdownAnchor([string]$Path, [string]$Anchor) {
    $seen = @{}
    foreach ($heading in [regex]::Matches((Read-MarkdownBody $Path), '(?m)^ {0,3}#{1,6}[ \t]+([^\r\n]+)')) {
        $slug = ($heading.Groups[1].Value.Trim().ToLowerInvariant() -replace '[^\p{L}\p{N}_ -]', '') -replace ' ', '-'
        if ($seen.ContainsKey($slug)) {
            $seen[$slug]++
            $slug = "$slug-$($seen[$slug])"
        }
        else {
            $seen[$slug] = 0
        }

        if ($slug -ceq $Anchor) {
            return $true
        }
    }

    return $false
}

$repositoryRoot = Split-Path -Parent $PSScriptRoot
$failures = [Collections.Generic.List[string]]::new()
$checked = 0

$documents = if ($Guide) {
    $Guide
}
else {
    Push-Location -LiteralPath $repositoryRoot
    try {
        git --no-optional-locks -c core.quotepath=false ls-files --cached --others --exclude-standard -- '*.md' |
            ForEach-Object { Join-Path $repositoryRoot $_ } |
            Where-Object { Test-Path -LiteralPath $_ -PathType Leaf }
    }
    finally {
        Pop-Location
    }
}

foreach ($document in $documents) {
    $path = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($document)
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        $failures.Add("Missing Markdown document $path")
        continue
    }

    $links = [regex]::Matches((Read-MarkdownBody $path), '\[[^\]\r\n]+\]\((<[^>\r\n]+>|[^)\s]+)\)')
    foreach ($link in $links) {
        $destination = $link.Groups[1].Value.Trim('<', '>')
        if ($destination -match '^[a-zA-Z][a-zA-Z0-9+.-]*:') {
            continue
        }

        $checked++
        $parts = $destination.Split('#', 2)
        $target = if ($parts[0]) {
            [IO.Path]::GetFullPath([Uri]::UnescapeDataString($parts[0]), (Split-Path -Parent $path))
        }
        else {
            $path
        }

        if (-not (Test-Path -LiteralPath $target)) {
            $failures.Add("$document links to missing path $destination")
        }
        elseif ($parts.Length -eq 2 -and $target -like '*.md' -and
            -not (Test-MarkdownAnchor $target ([Uri]::UnescapeDataString($parts[1])))) {
            $failures.Add("$document links to missing heading $destination")
        }
    }
}

if ($failures.Count -gt 0) {
    throw ($failures -join "`n")
}

Write-Output "Verified $checked relative Markdown links and headings."
