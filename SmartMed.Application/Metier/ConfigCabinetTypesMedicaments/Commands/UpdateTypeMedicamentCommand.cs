using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Commands
{
    public class UpdateTypeMedicamentCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public int? IdCabinet { get; set; }
    }
}
