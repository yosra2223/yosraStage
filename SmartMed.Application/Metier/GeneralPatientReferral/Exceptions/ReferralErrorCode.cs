using System;

namespace SmartMed.Application.Metier.GeneralPatientReferral.Exceptions
{
    public enum ReferralErrorCode
    {
        None = 0,

        // Referral
        ReferralNotFound = 1,
        ReferralInvalidData = 2,
        ReferralUnauthorizedAccess = 3,

        // Relations / FK
        PatientNotFound = 10,
        MedecinSourceNotFound = 11,
        MedecinCibleNotFound = 12,
        DocumentNotFound = 13,

        // Général
        DatabaseError = 20,
        ValidationError = 21
    }
}
