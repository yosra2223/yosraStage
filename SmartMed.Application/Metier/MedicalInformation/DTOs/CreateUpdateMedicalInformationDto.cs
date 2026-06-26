using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.MedicalInformation.DTOs
{
 
        /// <summary>
        /// DTO utilisé pour créer ou mettre à jour une information médicale.
        /// </summary>
        public class CreateUpdateMedicalInformationDto
        {
            public string Label { get; set; } = string.Empty;

            /// <summary>
            /// Cabinet auquel l’information est rattachée.
            /// </summary>
            public int IdCabinet { get; set; }
        }
    

}
