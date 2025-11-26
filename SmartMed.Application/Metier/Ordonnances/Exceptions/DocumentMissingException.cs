using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Ordonnances.Exceptions
{
    public class DocumentMissingException : BusinessException
    {
        public DocumentMissingException()
            : base("DocumentPath requis pour l’ordonnance.", ErrorCode.DocumentMissing) { }
    }
}
