$files = Get-ChildItem -Recurse -File -Path "C:\Game\Assets" -Include "*.cs", "*.md" | Where-Object {
    $_.FullName -notmatch '\\.(git|opencode|vs|idea|Library|Logs|Temp|obj|Builds|UserSettings|Packages|node_modules|dist|build)\\'
}

Write-Host "Found $($files.Count) files to audit"

$findings = @()

foreach ($file in $files) {
    try {
        $content = Get-Content -Path $file.FullName -Raw -ErrorAction Stop
    } catch {
        continue
    }
    $lines = $content -split "`r?`n"
    $rel = $file.FullName.Substring("C:\Game".Length + 1)
    
    for ($i = 0; $i -lt $lines.Count; $i++) {
        $line = $lines[$i]
        $lineNum = $i + 1
        if ([string]::IsNullOrWhiteSpace($line)) { continue }
        
        # Prose: comments that restate code
        if ($line -match '^\s*//\s*(.+)$') {
            $comment = $matches[1].Trim()
            if ($comment -match '^(increment|decrement|set|assign|initialize|create|add|remove|delete|check|validate|calculate|compute|get|return|if|else|for|while|switch|case|break|continue)') {
                $findings += $rel + ":" + $lineNum + "  [prose]  Comment restates code: " + $comment + " -> delete. (~1 line)"
            }
            if ($comment.Length -gt 80 -and $comment -match '(basically|actually|really|just|simply|obviously|clearly|note that|please note|it is important to|in order to)') {
                $short = $comment.Substring(0, [Math]::Min(60, $comment.Length))
                $findings += $rel + ":" + $lineNum + "  [prose]  Verbose/filler comment: " + $short + "... -> tighten. (~1 line)"
            }
        } else {
            # Magic numbers
            $nums = [regex]::Matches($line, '\b\d+\.\d+f?\b')
            if ($nums.Count -gt 0) {
                $vals = @()
                foreach ($n in $nums.Value) {
                    $v = $n.TrimEnd('f')
                    if ([double]$v -gt 1 -and [double]$v -lt 1000) {
                        $vals += $v
                    }
                }
                if ($vals.Count -gt 0) {
                    $findings += $rel + ":" + $lineNum + "  [code]  Magic number(s): " + ($vals -join ', ') + " -> extract to const. (~1 line)"
                }
            }
        }
    }
    
    # File-level: long files
    if ($lines.Count -gt 500) {
        $findings += $rel + "  [code]  File too long (" + $lines.Count + " lines) -> decompose into focused modules. (~" + ($lines.Count - 300) + " lines)"
    } elseif ($lines.Count -gt 300) {
        $findings += $rel + "  [code]  File long (" + $lines.Count + " lines) -> consider splitting. (~" + ($lines.Count - 200) + " lines)"
    }
    
    # Duplicate method names
    $methodNames = @()
    foreach ($line in $lines) {
        if ($line -match '^\s*(private|public|internal)\s+\w+\s+(\w+)\s*\(') {
            $methodNames += $matches[2]
        }
    }
    $dupes = $methodNames | Group-Object | Where-Object { $_.Count -gt 1 } | Select-Object -ExpandProperty Name
    if ($dupes.Count -gt 0) {
        $findings += $rel + "  [code]  Duplicate method names: " + ($dupes -join ', ') + " -> consolidate. (~" + ($dupes.Count * 5) + " lines)"
    }
}

function ExtractLines($f) {
    if ($f -match '~(\d+)') { return [int]$matches[1] }
    return 1
}

$findings = $findings | Sort-Object { ExtractLines $_ } -Descending

Write-Host "`n=== CHISLE AUDIT FINDINGS (Assets only) ==="

$findings | Select-Object -First 100 | ForEach-Object { Write-Host $_ }

$codeFindings = ($findings | Where-Object { $_ -match '\[code\]' }).Count
$proseFindings = ($findings | Where-Object { $_ -match '\[prose\]' }).Count
$totalLines = ($findings | ForEach-Object { ExtractLines $_ } | Measure-Object -Sum).Sum

Write-Host "`n$($findings.Count) findings: $codeFindings code, $proseFindings prose. Est. removable: ~$totalLines lines."
if ($findings.Count -gt 0) {
    Write-Host "Biggest win: $($findings[0])"
}