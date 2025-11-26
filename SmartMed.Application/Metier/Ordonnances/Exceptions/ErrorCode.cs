using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Ordonnances.Exceptions
{
    /// <summary>
    /// Codes d’erreurs métier pour les ordonnances.
    /// </summary>
    public enum ErrorCode
    {
        ValidationError = 1000,
        NotFound = 1404,
        Conflict = 1409,
        Forbidden = 1403,
        PreconditionFailed = 1428,

        // Spécifiques aux ordonnances
        OrdonnanceNotFound = 2001,
        PatientNotFound = 2002,
        MedecinNotFound = 2003,
        ConsultationNotFound = 2004,
        DocumentMissing = 2005,
        SharingNotAllowed = 2006
    }
}
