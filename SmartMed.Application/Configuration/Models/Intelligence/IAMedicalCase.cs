using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Configuration.Models.Intelligence
{
    public class IAMedicalCase
    {
        public int Id { get; set; } 
        public string? Nom { get; set; }
        public string? Symptomes { get; set; }
        public string? Diagnostic { get; set; }
        public string? Recommandation { get; set; }
        public bool Valide { get; set; }

        public string? Prompt { get; set; }

        public string? ReponseIA { get; set; }

        public string? Engine { get; set; }

        public DateTime Timestamp { get; set; }

        //  Propriété vectorielle non mappée 
        public List<float> EmbeddingVector { get; set; } = new();
    }

}
