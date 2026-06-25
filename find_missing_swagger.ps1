$ErrorActionPreference = "Stop"

$controllersPath = ".\SmartMed.WebApi\Controllers"
$files = Get-ChildItem -Path $controllersPath -Recurse -Filter "*.cs"

$missingEndpoints = @()

foreach ($file in $files) {
    $content = Get-Content $file.FullName
    $inClass = $false
    
    for ($i = 0; $i -lt $content.Count; $i++) {
        $line = $content[$i]
        
        # Detect start of class
        if ($line -match "public class \w+Controller") {
            $inClass = $true
        }
        
        # If in a controller class, look for public action methods
        if ($inClass -and ($line -match "^\s*public\s+(async\s+)?(Task<)?(I)?ActionResult(>)?\s+(\w+)\s*\(" -or $line -match "^\s*public\s+(async\s+)?(Task<)?(string|int|bool|object)(>)?\s+(\w+)\s*\(")) {
            $methodName = $matches[$matches.Count - 1] # Extract method name
            
            # Look backwards up to 5 lines for Http attributes or NonAction
            $hasHttpAttr = $false
            $hasNonAction = $false
            
            $start = [Math]::Max(0, $i - 5)
            for ($j = $i - 1; $j -ge $start; $j--) {
                if ($content[$j] -match "\[Http(Get|Post|Put|Delete|Patch|Options)") {
                    $hasHttpAttr = $true
                    break
                }
                if ($content[$j] -match "\[NonAction\]" -or $content[$j] -match "\[ApiExplorerSettings\(IgnoreApi") {
                    $hasNonAction = $true
                    break
                }
            }
            
            if (-not $hasHttpAttr -and -not $hasNonAction) {
                $missingEndpoints += [PSCustomObject]@{
                    Controller = $file.Name
                    Method = $methodName
                    LineNumber = $i + 1
                }
            }
        }
    }
}

if ($missingEndpoints.Count -gt 0) {
    Write-Host "Missing Http Attributes found:"
    $missingEndpoints | Format-Table
} else {
    Write-Host "No missing Http Attributes found in public controller methods."
}
