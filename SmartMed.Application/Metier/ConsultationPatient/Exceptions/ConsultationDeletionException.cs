using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConsultationPatient.Exceptions
{
    public class ConsultationDeletionException : Exception
    {
        public ConsultationDeletionException(int id)
            : base($"La consultation avec l’Id {id} ne peut pas être supprimée.") { }
    }
}
