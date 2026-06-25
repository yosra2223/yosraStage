using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.OrdonnanceMedicament.DTOs
{
    public class UpdateMedicamentDto
    {
        public string Dosage { get; set; } = string.Empty;
        public string Frequence { get; set; } = string.Empty;
        public string Duree { get; set; } = string.Empty;
        public string? Commentaire { get; set; }
    }
}
