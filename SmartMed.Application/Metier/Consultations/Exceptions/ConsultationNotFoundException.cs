using System;

namespace SmartMed.Application.Metier.Consultations.Exceptions
{
    public class ConsultationNotFoundException : Exception
    {
        public int ConsultationId { get; }

        public ConsultationNotFoundException(int consultationId)
            : base($"Consultation {consultationId} introuvable.")
        {
            ConsultationId = consultationId;
        }

        public ConsultationNotFoundException(int consultationId, string message)
            : base(message)
        {
            ConsultationId = consultationId;
        }
    }
}
