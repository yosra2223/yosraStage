using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Ordonnances.Exceptions
{
    public class SharingNotAllowedException : BusinessException
    {
        public SharingNotAllowedException(int id)
            : base($"Partage non autorisé pour l’ordonnance {id}.", ErrorCode.SharingNotAllowed, new { Id = id }) { }
    }
}
