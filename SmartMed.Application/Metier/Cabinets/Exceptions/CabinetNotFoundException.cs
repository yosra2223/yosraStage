using System;

namespace SmartMed.Application.Metier.Cabinets.Exceptions
{
    /// <summary>
    /// Exception levée lorsqu'un cabinet est introuvable en base.
    /// </summary>
    public class CabinetNotFoundException : Exception
    {
        /// <summary>
        /// Identifiant du cabinet introuvable.
        /// </summary>
        public int CabinetId { get; }

        /// <summary>
        /// Constructeur avec identifiant.
        /// </summary>
        public CabinetNotFoundException(int id)
            : base($"Aucun cabinet trouvé avec l'ID {id}")
        {
            CabinetId = id;
        }

        /// <summary>
        /// Constructeur avec identifiant et message personnalisé.
        /// </summary>
        public CabinetNotFoundException(int id, string message)
            : base(message)
        {
            CabinetId = id;
        }

        /// <summary>
        /// Constructeur avec identifiant, message et exception interne.
        /// </summary>
        public CabinetNotFoundException(int id, string message, Exception inner)
            : base(message, inner)
        {
            CabinetId = id;
        }
    }
}
