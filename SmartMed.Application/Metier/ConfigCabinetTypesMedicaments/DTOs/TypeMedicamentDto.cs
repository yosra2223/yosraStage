using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.DTOs
{
    public class TypeMedicamentDto
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public int? IdCabinet { get; set; }
    }

}
