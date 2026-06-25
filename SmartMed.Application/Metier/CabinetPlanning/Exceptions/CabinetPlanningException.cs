using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Exceptions
{
    public abstract class CabinetPlanningException : Exception
    {
        protected CabinetPlanningException(string message) : base(message) { }
    }

}
