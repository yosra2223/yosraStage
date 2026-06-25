using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Ordonnances.Exceptions
{
    public class ConsultationNotFoundException : BusinessException
    {
        public ConsultationNotFoundException(int idConsultation)
            : base($"Consultation {idConsultation} introuvable.", ErrorCode.ConsultationNotFound, new { IdConsultation = idConsultation }) { }
    }
}
