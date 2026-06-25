using System;

namespace SmartMed.Application.Metier.Patients.Exceptions
{
    /// <summary>
    /// Exception levée lorsqu'un patient est introuvable en base.
    /// </summary>
    public class PatientNotFoundException : Exception
    {
        /// <summary>
        /// Identifiant du patient introuvable.
        /// </summary>
        public int PatientId { get; }

        /// <summary>
        /// Constructeur avec identifiant.
        /// </summary>
        public PatientNotFoundException(int id)
            : base($"Aucun patient trouvé avec l'ID {id}")
        {
            PatientId = id;
        }

        /// <summary>
        /// Constructeur avec identifiant et message personnalisé.
        /// </summary>
        public PatientNotFoundException(int id, string message)
            : base(message)
        {
            PatientId = id;
        }

        /// <summary>
        /// Constructeur avec identifiant, message et exception interne.
        /// </summary>
        public PatientNotFoundException(int id, string message, Exception inner)
            : base(message, inner)
        {
            PatientId = id;
        }
    }
}
