using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConsultationPatient.DTOs
{
    public class CreatePatientConsultationDto
    {
        public int IdPatient { get; set; }
        public int IdMedecin { get; set; }
        public string NomPatient { get; set; } = string.Empty;
        public string NomMedecin { get; set; } = string.Empty;
        public DateOnly DateConsultation { get; set; }
        public string Motif { get; set; } = string.Empty;
        public string Conclusion { get; set; } = string.Empty;
    }

}
