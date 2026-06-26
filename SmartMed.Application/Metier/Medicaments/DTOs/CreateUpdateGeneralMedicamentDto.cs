using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Medicaments.DTOs
{
    
        /// <summary>
        /// DTO pour création et mise à jour d’un médicament.
        /// </summary>
        public class CreateUpdateGeneralMedicamentDto
        {
            public string Name { get; set; }
            public int IdType { get; set; }
            public decimal Qte { get; set; }
            public int IdUnit { get; set; }
            public string Description { get; set; }
            public int? IdCabinet { get; set; }
        }
    

}
