using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Exceptions
{
    public class InvalidPeriodException : CabinetPlanningException
    {
        public InvalidPeriodException(DateOnly start, DateOnly end)
            : base($"Période invalide : début {start:yyyy-MM-dd}, fin {end:yyyy-MM-dd}.") { }
    }

}
