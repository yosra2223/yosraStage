using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.LettreMedecin.Exceptions
{
    public enum LettreMedecinErrorCode
    {
        None = 0,

        // Lettre
        LettreNotFound = 1,
        LettreAlreadyArchived = 2,
        LettreNotPortable = 3,
        LettreInvalidUpdate = 4,

        // Médecins
        MedecinSourceNotFound = 10,
        MedecinDestinataireNotFound = 11,
        MedecinIdentique = 12,

        // Patient
        PatientNotFound = 20,

        // Document
        DocumentMissing = 30,
        DocumentInvalidPath = 31,
        DocumentTooLarge = 32,

        // Général
        UnauthorizedAccess = 40,
        ValidationError = 41,
        DatabaseError = 42
    }
}