using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Ordonnances.Exceptions
{
    public class PatientNotFoundException : BusinessException
    {
        public PatientNotFoundException(int idPatient)
            : base($"Patient {idPatient} introuvable.", ErrorCode.PatientNotFound, new { IdPatient = idPatient }) { }
    }
}
