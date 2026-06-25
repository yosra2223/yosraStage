using System;

namespace SmartMed.Application.Metier.Consultations.Exceptions
{
    public class ConsultationConflictException : Exception
    {
        public int? ConsultationId { get; }

        public ConsultationConflictException(string message)
            : base(message)
        {
        }

        public ConsultationConflictException(int consultationId, string message)
            : base(message)
        {
            ConsultationId = consultationId;
        }
    }
}
