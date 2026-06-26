using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.DTOs
{
    public class PatientAllergieDto
    {
        //public int Id { get; set; }
        public int IdPatient { get; set; }
        public string NomPatient { get; set; } = string.Empty;
        public string TypeAllergie { get; set; } = string.Empty;
        public string Substance { get; set; } = string.Empty;
        public string Reaction { get; set; } = string.Empty;
        public string Gravite { get; set; }
    }
}
