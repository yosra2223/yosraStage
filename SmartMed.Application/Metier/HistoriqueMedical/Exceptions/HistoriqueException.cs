using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.HistoriqueMedical.Exceptions
{
    public class HistoriqueException : Exception
    {
        public class HistoriqueMedicalNotFoundException : Exception
        {
            public HistoriqueErrorCode ErrorCode { get; }

            public HistoriqueMedicalNotFoundException(int historiqueId)
                : base($"Historique médical introuvable (Id = {historiqueId})")
            {
                ErrorCode = HistoriqueErrorCode.HistoriqueNotFound;
            }

            public HistoriqueMedicalNotFoundException(string? message) : base(message)
            {
            }
        }
    }
}
