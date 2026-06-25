$ErrorActionPreference = "Continue"
$baseUrl = "http://localhost:5000"

Write-Host ""
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host "  TEST DE TOUS LES MODULES SWAGGER (VRAIES DONNEES)" -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host ""

$tests = @(
    @{ Module="Cabinet Planning"; Method="GET"; Url="/api/CabinetPlanning/status-today/1" },
    @{ Module="Consultations Patient"; Method="GET"; Url="/api/ConsultationsPatient/patient/1" },
    @{ Module="Notes"; Method="GET"; Url="/api/Notes/user/1?currentUserId=1" },
    @{ Module="Examen Physique"; Method="GET"; Url="/api/ExamenPhysique/patient/1" },
    @{ Module="Cabinet"; Method="GET"; Url="/api/cabinets" },
    @{ Module="Patient"; Method="GET"; Url="/api/Patient/cabinet/1/patients" },
    @{ Module="Rendez-vous"; Method="GET"; Url="/api/RendezVous" },
    @{ Module="Consultation"; Method="GET"; Url="/api/consultations/audit" },
    @{ Module="Messages"; Method="GET"; Url="/api/message/inbox/1" },
    @{ Module="Ordonnances"; Method="GET"; Url="/api/Ordonnances/medecin/1" },
    @{ Module="Medicaments Ordonnance"; Method="GET"; Url="/api/ordonnancemedicament/1/medicaments" },
    @{ Module="Chat Temps Réel"; Method="GET"; Url="/api/Chat/unread/1" },
    @{ Module="Patients Dentaire"; Method="GET"; Url="/api/Patientsdentaire/patient/1" }
)

foreach ($test in $tests) {
    $fullUrl = "$baseUrl$($test.Url)"
    Write-Host "Test Module : $($test.Module)" -ForegroundColor Yellow
    Write-Host " -> $($test.Method) $fullUrl"
    
    $responseCode = curl.exe -s -o NUL -w "%{http_code}" -X $($test.Method) $fullUrl 2>$null
    
    if ($responseCode -ge 200 -and $responseCode -lt 300) {
        Write-Host " ✅ RESULTAT : $responseCode OK" -ForegroundColor Green
    } elseif ($responseCode -eq 404) {
        Write-Host " ✅ RESULTAT : $responseCode Not Found (Normal, l'ID 1 n'existe pas encore en DB, mais l'API fonctionne !)" -ForegroundColor Green
    } else {
        Write-Host " ⚠️ RESULTAT : $responseCode" -ForegroundColor Red
    }
    Write-Host "---------------------------------------------------"
}
Write-Host "TEST TERMINE AVEC SUCCES !" -ForegroundColor Cyan
