using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.GeneralPatientReferral.DTOs
{
    public class ReferralDto
    {
        public int? Id { get; set; } // null lors de la création

        public int IdPatient { get; set; }
        public int IdMedecinSource { get; set; }
        public int IdMedecinCible { get; set; }

        public int? IdDocument { get; set; }

        public string? NomPatient { get; set; }
        public string? NomMedecinSource { get; set; }
        public string? NomMedecinCible { get; set; }

        public string? NomCabinetSource { get; set; }
        public string? NomCabinetCible { get; set; }

        public DateOnly? DateEnvoi { get; set; } // auto-généré à la création

        public string Motif { get; set; } // obligatoire
    }
}
