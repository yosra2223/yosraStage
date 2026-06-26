using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Allergies.DTOs
{

        /// <summary>
        /// DTO de lecture : représente une allergie globale telle qu’elle est exposée par l’API.
        /// </summary>
        public class GeneralAllergyDto
        {
            public int Id { get; set; }
            public string Allergy { get; set; } = string.Empty;
            public string? Description { get; set; }
            public string Id_User_Created { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; }
            public bool IsArchived { get; set; }
            public DateTime? ArchivedAt { get; set; }
        }

        /// <summary>
        /// DTO d’écriture : utilisé pour créer ou mettre à jour une allergie globale.
        /// </summary>
        public class CreateUpdateGeneralAllergyDto
        {
            public string Allergy { get; set; } = string.Empty;
            public string? Description { get; set; }
        }
    



}
