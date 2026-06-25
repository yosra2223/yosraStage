using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Exceptions
{
    public class InvalidShiftTimeException : CabinetPlanningException
    {
        public InvalidShiftTimeException(TimeOnly open, TimeOnly close)
            : base($"Heures de shift invalides : ouverture {open}, fermeture {close}.") { }
    }

}
