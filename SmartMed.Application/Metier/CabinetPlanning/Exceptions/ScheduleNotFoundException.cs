using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Exceptions
{
    public class ScheduleNotFoundException : CabinetPlanningException
    {
        public ScheduleNotFoundException(DateOnly date)
            : base($"Aucun planning trouvé pour la date {date:yyyy-MM-dd}.") { }
    }

}
