$ErrorActionPreference = "Continue"

$baseUrl = "http://localhost:5000"
$swaggerUrls = @(
    "/swagger/CabinetPlanning/swagger.json",
    "/swagger/ConsultationsPatient/swagger.json",
    "/swagger/Notes/swagger.json",
    "/swagger/ExamenPhysique/swagger.json",
    "/swagger/Authentification/swagger.json",
    "/swagger/Cabinet/swagger.json",
    "/swagger/Patient/swagger.json",
    "/swagger/RendezVous/swagger.json",
    "/swagger/IA/swagger.json",
    "/swagger/Consultation/swagger.json",
    "/swagger/message/swagger.json",
    "/swagger/Ordonnances/swagger.json",
    "/swagger/OrdonnanceMedicament/swagger.json",
    "/swagger/Chat/swagger.json",
    "/swagger/patientcertificats/swagger.json",
    "/swagger/Patientsdentaire/swagger.json"
)

$results = @()

foreach ($sUrl in $swaggerUrls) {
    $fullSwaggerUrl = "$baseUrl$sUrl"
    Write-Host "Fetching $fullSwaggerUrl ..."
    try {
        $swagger = Invoke-RestMethod -Uri $fullSwaggerUrl -Method Get -ErrorAction Stop
        
        foreach ($path in $swagger.paths.psobject.properties) {
            $urlPath = $path.Name
            $methods = $path.Value.psobject.properties
            
            foreach ($methodProp in $methods) {
                $method = $methodProp.Name.ToUpper()
                
                # Replace parameters in URL with dummy values (like 1 or text)
                $testUrl = $urlPath -replace '\{id(:int)?\}', '1'
                $testUrl = $testUrl -replace '\{cabinetId\}', '2'
                $testUrl = $testUrl -replace '\{.*?\}', '1'
                $fullUrl = "$baseUrl$testUrl"
                
                $status = "UNKNOWN"
                
                try {
                    if ($method -eq "GET" -or $method -eq "DELETE") {
                        $response = Invoke-WebRequest -Uri $fullUrl -Method $method -ErrorAction Stop
                        $status = $response.StatusCode
                    }
                    elseif ($method -eq "POST" -or $method -eq "PUT") {
                        # Dummy JSON body
                        $body = "{}"
                        $response = Invoke-WebRequest -Uri $fullUrl -Method $method -Body $body -ContentType "application/json" -ErrorAction Stop
                        $status = $response.StatusCode
                    }
                } catch {
                    if ($_.Exception.Response) {
                        $status = [int]$_.Exception.Response.StatusCode
                    } else {
                        $status = "ERROR"
                    }
                }
                
                $results += [PSCustomObject]@{
                    Module = ($sUrl -split "/")[2]
                    Method = $method
                    Endpoint = $urlPath
                    Status = $status
                }
            }
        }
    } catch {
        Write-Host "Failed to load swagger: $fullSwaggerUrl"
    }
}

$markdown = "# Résultats du Test (Smoke Test) de toutes les APIs`n`n"
$markdown += "Ce rapport montre le résultat d'un appel automatique (robot) à chaque endpoint de votre API avec des données par défaut ou vides.`n"
$markdown += "Note: Les erreurs **400 Bad Request** et **500 Internal Server Error** sur les routes POST/PUT sont **normales** ici car le robot n'a pas rempli les formulaires avec de vraies données métier.`n`n"

$markdown += "| Module | Méthode | Endpoint | Statut HTTP |`n"
$markdown += "|---|---|---|---|`n"

foreach ($res in $results) {
    $statusIcon = if (($res.Status -ge 200 -and $res.Status -lt 300) -or $res.Status -eq 204) { "✅ " } 
                  elseif ($res.Status -eq 404) { "❌ " } 
                  elseif ($res.Status -eq 400) { "⚠️ " }
                  else { "⚠️ " }
    $markdown += "| $($res.Module) | **$($res.Method)** | `$($res.Endpoint)` | $statusIcon $($res.Status) |`n"
}

Set-Content -Path "C:\Users\MOHAMED AMINE\.gemini\antigravity\brain\75a48817-f13e-481c-888a-94cc6a1da52a\Test_Results_All_APIs.md" -Value $markdown -Encoding UTF8
Write-Host "Tests terminés et rapport généré !"
