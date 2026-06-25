using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.AI.Models
{

    /// <summary>
    /// Représente une réponse médicale enrichie avec score, maturité, spécialité et mots médicaux extraits.
    /// </summary>
    public class IAMedicalCaseDetails
    {
        public string Diagnostic { get; set; } = "";
        public string? Recommandation { get; set; }
        public int Score { get; set; }
        public int Maturite { get; set; }
        public DateTime Timestamp { get; set; }
        public string Specialite { get; set; } = "Général";
        public List<string> MotsMedicaux { get; set; } = new();
        public List<float> EmbeddingVector { get; set; } = new();
        public float Similarite { get; set; }
        public float Confiance { get; set; }
        public string Source { get; set; } = "";


    }

}
