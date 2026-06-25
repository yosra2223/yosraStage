using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Exceptions
{
    public class DayAlreadyClosedException : CabinetPlanningException
    {
        public DayAlreadyClosedException(DateOnly date)
            : base($"Le jour {date:yyyy-MM-dd} est déjà marqué comme fermé.") { }
    }

}
