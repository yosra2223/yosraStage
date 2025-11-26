using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConsultationPatient.Exceptions
{
    public class ConsultationNotFoundException : Exception
    {
        public ConsultationNotFoundException(int id)
            : base($"La consultation avec l’Id {id} est introuvable.") { }
    }
}
