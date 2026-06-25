using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.GeneralUnit.Commands
{
    public class UpdateUnitCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public string Description { get; set; }
    }
}
