using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.MedicalInformation.DTOs
{
    
        /// <summary>
        /// DTO utilisé pour exposer une information médicale via l’API.
        /// </summary>
        public class MedicalInformationDto
        {
            public int Id { get; set; }
            public string Label { get; set; } = string.Empty;
            public int IdCabinet { get; set; }

            /// <summary>
            /// Indique si l’information est archivée.
            /// </summary>
            public bool IsArchived { get; set; }

            /// <summary>
            /// Date d’archivage (UTC) si applicable.
            /// </summary>
            public DateTime? ArchivedAtUtc { get; set; }
        }
    

}
