using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.HistoriqueMedical.DTOs
{
    public class CreateHistoriqueMedicalDto
    {
        
            public int IdPatient { get; set; }
            public int IdConsultation { get; set; }
            public int IdMedecin { get; set; }

            public string AntecedentsMedicaux { get; set; }
            public string AntecedentsChirurgicaux { get; set; }
            public string TraitementsChroniques { get; set; }
            public string AllergiesConnues { get; set; }
            public string HabitudesDeVie { get; set; }
            public string ContexteFamilial { get; set; }
            public string ContexteSocial { get; set; }
            public string TagsHistorique { get; set; }
            public string ScoreComplexite { get; set; }
            public string CommentaireMedecin { get; set; }




    }
}