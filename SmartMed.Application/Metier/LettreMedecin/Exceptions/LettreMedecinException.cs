using System;

namespace SmartMed.Application.Metier.LettreMedecin.Exceptions
{
    /// <summary>
    /// Exception métier pour le module LettreMedecin.
    /// Permet de lever des erreurs précises avec un code d'erreur.
    /// </summary>
    public class LettreMedecinException : Exception
    {
        public LettreMedecinErrorCode ErrorCode { get; }

        public LettreMedecinException(LettreMedecinErrorCode errorCode)
            : base(GetDefaultMessage(errorCode))
        {
            ErrorCode = errorCode;
        }

        public LettreMedecinException(LettreMedecinErrorCode errorCode, string message)
            : base(message)
        {
            ErrorCode = errorCode;
        }

        public LettreMedecinException(LettreMedecinErrorCode errorCode, string message, Exception innerException)
            : base(message, innerException)
        {
            ErrorCode = errorCode;
        }

        private static string GetDefaultMessage(LettreMedecinErrorCode code)
        {
            return code switch
            {
                LettreMedecinErrorCode.LettreNotFound => "La lettre médicale est introuvable.",
                LettreMedecinErrorCode.LettreAlreadyArchived => "La lettre est déjà archivée et ne peut pas être modifiée.",
                LettreMedecinErrorCode.LettreNotPortable => "La lettre n'est pas portable.",
                LettreMedecinErrorCode.LettreInvalidUpdate => "Mise à jour invalide de la lettre.",
                LettreMedecinErrorCode.MedecinSourceNotFound => "Le médecin source est introuvable.",
                LettreMedecinErrorCode.MedecinDestinataireNotFound => "Le médecin destinataire est introuvable.",
                LettreMedecinErrorCode.MedecinIdentique => "Le médecin source et le destinataire ne peuvent pas être identiques.",
                LettreMedecinErrorCode.PatientNotFound => "Le patient est introuvable.",
                LettreMedecinErrorCode.DocumentMissing => "Le document attaché est manquant.",
                LettreMedecinErrorCode.DocumentInvalidPath => "Le chemin du document est invalide.",
                LettreMedecinErrorCode.DocumentTooLarge => "Le document est trop volumineux.",
                LettreMedecinErrorCode.UnauthorizedAccess => "Accès non autorisé à cette lettre.",
                LettreMedecinErrorCode.ValidationError => "Erreur de validation des données.",
                LettreMedecinErrorCode.DatabaseError => "Erreur lors de l'accès à la base de données.",
                _ => "Une erreur inconnue est survenue dans le module LettreMedecin."
            };
        }
    }
}
