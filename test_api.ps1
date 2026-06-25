$ErrorActionPreference = "Stop"
$baseUrl = "http://localhost:5000/api"

Write-Host "1. Creation d un cabinet..."
$cabinetJson = @{
    name = "Cabinet Auto-Test"
    address = "123 Test API"
    phoneNumber = "00000000"
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "$baseUrl/cabinets" -Method Post -Body $cabinetJson -ContentType "application/json"
    $cabinetId = $response.id
    if (-not $cabinetId) { $cabinetId = $response.Id }
    Write-Host "Cabinet cree avec succes ! ID: $cabinetId"

    Write-Host "2. Creation d une periode de planning..."
    $scheduleJson = @{
        cabinetId = $cabinetId
        startDate = "2026-06-23"
        endDate = "2026-06-30"
        openTime = "08:00:00"
        closeTime = "18:00:00"
    } | ConvertTo-Json

    Invoke-RestMethod -Uri "$baseUrl/CabinetPlanning/schedule-period" -Method Post -Body $scheduleJson -ContentType "application/json"
    Write-Host "Periode de planning creee avec succes !"

    Write-Host "3. Recuperation du calendrier..."
    $calendar = Invoke-RestMethod -Uri "$baseUrl/CabinetPlanning/$cabinetId/calendar?month=6&year=2026" -Method Get
    Write-Host "Calendrier recupere. Nombre de jours generes: $($calendar.Count)"
    $calendar | Select-Object -First 2 | ConvertTo-Json -Depth 3
} catch {
    Write-Host "Erreur :" $_.Exception.Message
    if ($_.ErrorDetails) {
        Write-Host "Details :" $_.ErrorDetails.Message
    }
}
