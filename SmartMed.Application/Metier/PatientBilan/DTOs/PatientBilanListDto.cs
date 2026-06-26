using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientBilan.DTOs
{
    public class PatientBilanListDto
    {
        public int Id { get; set; }
        public string TypeBilan { get; set; }
        public DateTime DateBilan { get; set; }
        public string? Resultat { get; set; }
        public bool IsArchived { get; set; }
    }
}
