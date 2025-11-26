using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Ordonnances.Exceptions
{
    public class OrdonnanceNotFoundException : BusinessException
    {
        public OrdonnanceNotFoundException(int id)
            : base($"Ordonnance {id} introuvable.", ErrorCode.OrdonnanceNotFound, new { Id = id }) { }
    }
}
