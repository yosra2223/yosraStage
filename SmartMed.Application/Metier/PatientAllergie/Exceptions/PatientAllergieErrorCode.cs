using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Exceptions
{
    public enum PatientAllergieErrorCode
    {
        None = 0,

        // Allergie
        AllergieNotFound = 1,
        AllergieAlreadyExists = 2,
        UnauthorizedAccess = 3,

        // Patient
        PatientNotFound = 10,
        PatientHasNoAllergies = 11,

        // Général
        DatabaseError = 20,
        ValidationError = 21
    }
}
