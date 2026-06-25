using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;


namespace SmartMed.Application.Metier.ConfigCabinetTraitmentTypes.Commands
{
    public class CreateTraitmentTypeCommand : IRequest<int>
    {
        public string Label { get; set; }
        public decimal? DefaultPrice { get; set; }
        public string Description { get; set; }
        public int? IdCabinet { get; set; }
    }
}
