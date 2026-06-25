using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.DTOs
{
    public class ScheduleWeekendRequest
    {
        public int CabinetId { get; set; }
        public int Year { get; set; }
        public TimeOnly OpenTime { get; set; }
        public TimeOnly CloseTime { get; set; }

        [Required]
        [RegularExpression("Samedi|Dimanche", ErrorMessage = "Le nom du jour doit être 'Samedi' ou 'Dimanche'.")]
        public string DayName { get; set; }

        public bool Repos { get; set; } = false;
    }

}
