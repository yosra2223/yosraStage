using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Medicaments.DTOs
{
  
        /// <summary>
        /// DTO de lecture pour exposer un médicament dans l’API.
        /// </summary>
        public class GeneralMedicamentDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int IdType { get; set; }
            public decimal Qte { get; set; }
            public int IdUnit { get; set; }
            public string Description { get; set; }
            public int? IdCabinet { get; set; }

            // Traçabilité
            public bool IsArchived { get; set; }
            public DateTime? ArchivedAt { get; set; }
            public string Id_User_Created { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    
}
