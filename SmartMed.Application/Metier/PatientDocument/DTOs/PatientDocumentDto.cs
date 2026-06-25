using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientDocument.DTOs
{
   public class PatientDocumentDto
    {
        public int Id { get; set; }

        public int IdPatient { get; set; }
        public int? IdConsultation { get; set; }
        public int? IdMedecin { get; set; }

        public string? NomPatient { get; set; }
        public string? NomMedecin { get; set; }
        public string? NomCabinet { get; set; }

        public int? TypeDocument { get; set; }

        public DateTime? DateDocument { get; set; }

        public string LienFichier { get; set; }
        public string Description { get; set; }

        public bool IsPortable { get; set; }
    }



}
