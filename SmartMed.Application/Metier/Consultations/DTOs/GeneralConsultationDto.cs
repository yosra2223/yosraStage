using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Consultations.DTOs
{
    public class GeneralConsultationDto
    {
        public int Id { get; set; }
        public int? IdPatient { get; set; }
        public int? Doctor { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool Closed { get; set; }
        public string? Result { get; set; }
        public int RestDays { get; set; }
        public string? Description { get; set; }
    }

}
