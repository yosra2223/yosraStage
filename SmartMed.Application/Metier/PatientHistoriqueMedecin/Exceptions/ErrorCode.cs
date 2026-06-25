using System;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Exceptions
{
    /// <summary>
    /// Codes d’erreurs métier pour l’API PatientHistoriqueMedecin.
    /// </summary>
    public enum ErrorCode
    {
        // Erreurs génériques
        ValidationError = 1000,
        NotFound = 1404,
        Conflict = 1409,
        Forbidden = 1403,
        PreconditionFailed = 1428,

        // Spécifiques à l’historique patient-médecin
        HistoriqueNotFound = 2101,
        PatientNotFound = 2102,
        MedecinNotFound = 2103,
        InvalidPeriod = 2104,
        DuplicateRelation = 2105,
        RelationArchived = 2106
    }
}
