using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.DTOs
{
    public class FullDayDetailsDto
    {
        public DateOnly Date { get; set; }
        public string? Statut { get; set; } // "Fermé", "Ouvert", "Inconnu"
        public string? Reason { get; set; } // Motif si fermé ou inconnu
        public string? DayName { get; set; }
        public TimeOnly? OpenTime { get; set; }
        public TimeOnly? CloseTime { get; set; }
        public string? ScheduleLabel { get; set; }
        public DateOnly? ScheduleStart { get; set; }
        public DateOnly? ScheduleEnd { get; set; }
    }

}
