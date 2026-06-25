using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace SmartMed.Application.Metier.ConfigCabinetTraitmentType.Commands
{

    public class DeleteTraitmentTypeCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
