$baseUrl = "https://localhost:7277"

$swaggerModules = @(
    @{Name="CabinetPlanning"; Url="/swagger/CabinetPlanning/swagger.json"},
    @{Name="ConsultationsPatient"; Url="/swagger/ConsultationsPatient/swagger.json"},
    @{Name="Notes"; Url="/swagger/Notes/swagger.json"},
    @{Name="ExamenPhysique"; Url="/swagger/ExamenPhysique/swagger.json"},
    @{Name="Authentification"; Url="/swagger/Authentification/swagger.json"},
    @{Name="Cabinet"; Url="/swagger/Cabinet/swagger.json"},
    @{Name="Patient"; Url="/swagger/Patient/swagger.json"},
    @{Name="RendezVous"; Url="/swagger/RendezVous/swagger.json"},
    @{Name="IA"; Url="/swagger/IA/swagger.json"},
    @{Name="Consultation"; Url="/swagger/Consultation/swagger.json"},
    @{Name="Messages"; Url="/swagger/message/swagger.json"},
    @{Name="Ordonnances"; Url="/swagger/Ordonnances/swagger.json"},
    @{Name="OrdonnanceMedicament"; Url="/swagger/OrdonnanceMedicament/swagger.json"},
    @{Name="Chat"; Url="/swagger/Chat/swagger.json"},
    @{Name="Certificats"; Url="/swagger/patientcertificats/swagger.json"},
    @{Name="PatientsDentaire"; Url="/swagger/Patientsdentaire/swagger.json"}
)

$results = @()

foreach ($module in $swaggerModules) {
    Write-Host "--- Module: $($module.Name) ---"
    $jsonRaw = curl.exe -k -s "$baseUrl$($module.Url)" 2>$null
    if (-not $jsonRaw) {
        Write-Host "  SKIP: Could not load swagger spec"
        continue
    }
    $swagger = $jsonRaw | ConvertFrom-Json
    
    foreach ($pathProp in $swagger.paths.psobject.properties) {
        $urlPath = $pathProp.Name
        
        foreach ($methodProp in $pathProp.Value.psobject.properties) {
            $method = $methodProp.Name.ToUpper()
            
            # Replace path parameters
            $testUrl = $urlPath -replace '\{id(:int)?\}', '1'
            $testUrl = $testUrl -replace '\{cabinetId\}', '2'
            $testUrl = $testUrl -replace '\{patientId\}', '1'
            $testUrl = $testUrl -replace '\{consultationId\}', '1'
            $testUrl = $testUrl -replace '\{.*?\}', '1'
            $fullUrl = "$baseUrl$testUrl"
            
            if ($method -eq "GET") {
                $httpCode = curl.exe -k -s -o NUL -w "%{http_code}" -X GET $fullUrl 2>$null
            }
            elseif ($method -eq "DELETE") {
                $httpCode = curl.exe -k -s -o NUL -w "%{http_code}" -X DELETE $fullUrl 2>$null
            }
            elseif ($method -eq "POST") {
                $httpCode = curl.exe -k -s -o NUL -w "%{http_code}" -X POST $fullUrl -H "Content-Type: application/json" -d "{}" 2>$null
            }
            elseif ($method -eq "PUT") {
                $httpCode = curl.exe -k -s -o NUL -w "%{http_code}" -X PUT $fullUrl -H "Content-Type: application/json" -d "{}" 2>$null
            }
            else {
                $httpCode = "SKIP"
            }
            
            $icon = switch ($httpCode) {
                {$_ -ge 200 -and $_ -lt 300} { "OK" }
                {$_ -eq 400} { "BAD_REQ" }
                {$_ -eq 404} { "NOT_FOUND" }
                {$_ -eq 500} { "SERVER_ERR" }
                default { $httpCode }
            }
            
            Write-Host "  $method $urlPath => $httpCode ($icon)"
            
            $results += [PSCustomObject]@{
                Module = $module.Name
                Method = $method
                Endpoint = $urlPath
                StatusCode = $httpCode
                Result = $icon
            }
        }
    }
}

Write-Host ""
Write-Host "========================================="
Write-Host "   RESUME FINAL"
Write-Host "========================================="
$okCount = ($results | Where-Object { [int]$_.StatusCode -ge 200 -and [int]$_.StatusCode -lt 300 }).Count
$badReqCount = ($results | Where-Object { $_.StatusCode -eq "400" }).Count
$notFoundCount = ($results | Where-Object { $_.StatusCode -eq "404" }).Count
$serverErrCount = ($results | Where-Object { $_.StatusCode -eq "500" }).Count
$totalCount = $results.Count

Write-Host "Total APIs testees     : $totalCount"
Write-Host "Succes (2xx)           : $okCount"
Write-Host "Bad Request (400)      : $badReqCount (normal pour POST/PUT sans body valide)"
Write-Host "Not Found (404)        : $notFoundCount"
Write-Host "Server Error (500)     : $serverErrCount"
Write-Host ""

# Save results as markdown
$md = "# Resultats du Test de TOUTES les APIs SmartMedIA`r`n`r`n"
$md += "| Module | Methode | Endpoint | Code HTTP | Resultat |`r`n"
$md += "|---|---|---|---|---|`r`n"
foreach ($r in $results) {
    $md += "| $($r.Module) | **$($r.Method)** | ``$($r.Endpoint)`` | $($r.StatusCode) | $($r.Result) |`r`n"
}
$md | Out-File -FilePath ".\test_results.md" -Encoding UTF8
Write-Host "Rapport sauvegarde dans test_results.md"
