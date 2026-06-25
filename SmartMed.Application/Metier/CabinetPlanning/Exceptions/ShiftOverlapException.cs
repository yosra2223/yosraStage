using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Exceptions
{
    public class ShiftOverlapException : CabinetPlanningException
    {
        public ShiftOverlapException(DateOnly date)
            : base($"Un shift existe déjà pour le jour {date:yyyy-MM-dd}.") { }
    }

}
