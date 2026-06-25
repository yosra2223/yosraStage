$ErrorActionPreference = "Continue"

$swaggerUrl = "http://localhost:5000/swagger/v1/swagger.json"
$baseUrl = "http://localhost:5000"

Write-Host "Téléchargement de la spécification Swagger..."
$swagger = Invoke-RestMethod -Uri $swaggerUrl -Method Get

$results = @()

foreach ($path in $swagger.paths.psobject.properties) {
    $urlPath = $path.Name
    $methods = $path.Value.psobject.properties
    
    foreach ($methodProp in $methods) {
        $method = $methodProp.Name.ToUpper()
        
        # Replace parameters in URL with dummy values
        $testUrl = $urlPath -replace '\{.*?\}', '1'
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
                $status = "ERROR: " + $_.Exception.Message
            }
        }
        
        $results += [PSCustomObject]@{
            Method = $method
            Endpoint = $urlPath
            Status = $status
        }
    }
}

Write-Host "`n=== RÉSULTATS DU TEST DE TOUTES LES APIs ===`n"
$results | Format-Table -AutoSize
