$ErrorActionPreference = "Stop"
$baseUrl = "http://localhost:5000/api"

$cabinetId = 2

Write-Host "1. Creation d une periode de planning..."
$scheduleJson = @{
    cabinetId = $cabinetId
    startDate = "2026-06-23"
    endDate = "2026-06-30"
    openTime = "08:00:00"
    closeTime = "18:00:00"
} | ConvertTo-Json

try {
    Invoke-RestMethod -Uri "$baseUrl/CabinetPlanning/schedule-period" -Method Post -Body $scheduleJson -ContentType "application/json"
    Write-Host "Periode de planning creee avec succes !"
} catch {
    Write-Host "Erreur Planning :" $_.Exception.Message
    $stream = $_.Exception.Response.GetResponseStream()
    $reader = New-Object IO.StreamReader($stream)
    Write-Host "Details: " $reader.ReadToEnd()
}

Write-Host "2. Recuperation du calendrier..."
try {
    $calendar = Invoke-RestMethod -Uri "$baseUrl/CabinetPlanning/$cabinetId/calendar?month=6&year=2026" -Method Get
    Write-Host "Calendrier recupere. Nombre de jours generes: $($calendar.Count)"
} catch {
    Write-Host "Erreur Calendrier :" $_.Exception.Message
}
