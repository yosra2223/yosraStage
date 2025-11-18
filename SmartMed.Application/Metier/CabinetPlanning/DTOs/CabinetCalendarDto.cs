using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.DTOs
{
    public class CabinetCalendarDto
    {
        public DateOnly Date { get; set; }
        public string? DayName { get; set; }
        public TimeOnly? OpenTime { get; set; }
        public TimeOnly? CloseTime { get; set; }
        public string? Statut { get; set; } // "Ouvert" ou "Fermé"
        public string? Reason { get; set; } // Motif de fermeture
    }


}
