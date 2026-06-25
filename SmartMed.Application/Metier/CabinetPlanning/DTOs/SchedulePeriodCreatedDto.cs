using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.DTOs
{
    public class SchedulePeriodCreatedDto
    {
        public int ScheduleId { get; set; }
        public string? Label { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }

}
