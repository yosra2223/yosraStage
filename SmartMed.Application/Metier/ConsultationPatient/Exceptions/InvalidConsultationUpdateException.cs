using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConsultationPatient.Exceptions
{
    public class InvalidConsultationUpdateException : Exception
    {
        public InvalidConsultationUpdateException(string message)
            : base(message) { }
    }
}
