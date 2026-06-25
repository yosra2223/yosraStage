using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.DTOs
{
    public class HistoriqueDto
    {
        public int Id { get; set; }
        public int IdPatient { get; set; }
        public int IdMedecin { get; set; }
        public string NomPatient { get; set; }
        public string NomMedecin { get; set; }
        public DateOnly DateDebut { get; set; }
        public DateOnly? DateFin { get; set; }
    }

}
