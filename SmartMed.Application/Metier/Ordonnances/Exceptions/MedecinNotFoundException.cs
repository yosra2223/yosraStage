using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Ordonnances.Exceptions
{
    public class MedecinNotFoundException : BusinessException
    {
        public MedecinNotFoundException(int idMedecin)
            : base($"Médecin {idMedecin} introuvable.", ErrorCode.MedecinNotFound, new { IdMedecin = idMedecin }) { }
    }
}
