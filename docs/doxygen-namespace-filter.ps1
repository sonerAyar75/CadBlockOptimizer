<#
.SYNOPSIS
    Doxygen INPUT_FILTER that makes modern C# readable for Doxygen.

.DESCRIPTION
    Doxygen 1.18 does not parse two C# features used in this code base:

    * File-scoped namespaces (`namespace X;`) are rewritten to the block form
      (`namespace X { ... }`).
    * Records are rewritten to classes (`record` -> `class`,
      `record struct` -> `struct`). For positional records each primary
      constructor parameter becomes a documented get-only property, using the
      text of its `<param>` tag, which is then removed from the type comment.

    Only Doxygen's in-memory copy changes; the source files are not modified.
#>
param(
    [Parameter(Mandatory)] [string] $Path
)

$text = [System.IO.File]::ReadAllText($Path) -replace "`r`n", "`n"

# Splits "Type A, Type<B, C> D" at top-level commas only.
function Split-Parameters([string] $list) {
    $parts = @(); $depth = 0; $current = ''
    foreach ($ch in $list.ToCharArray()) {
        if ($ch -eq '<' -or $ch -eq '(' -or $ch -eq '[') { $depth++ }
        elseif ($ch -eq '>' -or $ch -eq ')' -or $ch -eq ']') { $depth-- }
        if ($ch -eq ',' -and $depth -eq 0) { $parts += $current; $current = '' } else { $current += $ch }
    }
    if ($current.Trim()) { $parts += $current }
    return $parts | ForEach-Object { $_.Trim() } | Where-Object { $_ }
}

$recordPattern = '(?m)(?<doc>(?:^[ \t]*///[^\n]*\n)*)(?<mods>^[ \t]*[^\n(/]*?)\brecord\s+(?<struct>struct\s+)?(?<name>\w+)(?:\s*\((?<params>[^)]*)\))?(?<rest>[^\n{;]*)\s*(?<end>[;{])'

$text = [regex]::Replace($text, $recordPattern, {
    param($m)

    $doc = $m.Groups['doc'].Value
    $indent = ([regex]::Match($m.Groups['mods'].Value, '^[ \t]*')).Value
    $kind = if ($m.Groups['struct'].Success) { 'struct' } else { 'class' }
    $header = $m.Groups['mods'].Value + $kind + ' ' + $m.Groups['name'].Value + $m.Groups['rest'].Value.TrimEnd()

    if (-not $m.Groups['params'].Success) {
        $tail = if ($m.Groups['end'].Value -eq '{') { "`n$indent{" } else { "`n$indent{`n$indent}" }
        return $doc + $header + $tail
    }

    # Collect <param> texts from the type comment, then drop them from it.
    $plainDoc = ($doc -split "`n" | ForEach-Object { $_ -replace '^\s*///\s?', '' }) -join ' '
    $paramDocs = @{}
    foreach ($p in [regex]::Matches($plainDoc, '<param name="(\w+)">\s*(.*?)\s*</param>')) {
        $paramDocs[$p.Groups[1].Value] = $p.Groups[2].Value
    }
    $docWithoutParams = [regex]::Replace($doc, '(?ms)^[ \t]*///[ \t]*<param name="\w+">.*?</param>[ \t]*\n', '')

    $members = foreach ($parameter in Split-Parameters $m.Groups['params'].Value) {
        $tokens = $parameter -split '\s+'
        $propName = $tokens[-1]
        $propType = ($tokens[0..($tokens.Count - 2)]) -join ' '
        $summary = if ($paramDocs.ContainsKey($propName)) { $paramDocs[$propName] } else { $propName }
        "$indent    /// <summary>$summary</summary>`n$indent    public $propType $propName { get; }`n"
    }

    $body = "`n$indent{`n" + ($members -join '')
    if ($m.Groups['end'].Value -eq '{') { return $docWithoutParams + $header + $body }
    return $docWithoutParams + $header + $body + "$indent}`n"
})

$namespacePattern = '(?m)^namespace\s+([\w.]+)\s*;'
if ($text -match $namespacePattern) {
    $text = [regex]::Replace($text, $namespacePattern, 'namespace $1 {', 1) + "`n}`n"
}

$stdout = [Console]::OpenStandardOutput()
$bytes = [System.Text.UTF8Encoding]::new($false).GetBytes($text)
$stdout.Write($bytes, 0, $bytes.Length)
$stdout.Flush()
