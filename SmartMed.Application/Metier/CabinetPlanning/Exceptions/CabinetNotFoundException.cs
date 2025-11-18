using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Exceptions
{
    public class CabinetNotFoundException : CabinetPlanningException
    {
        public CabinetNotFoundException(int cabinetId)
            : base($"Le cabinet #{cabinetId} est introuvable ou inactif.") { }
    }

}
