using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.GeneralUnit.Commands
{
    public class CreateUnitCommand : IRequest<int>
    {
        public string Libelle { get; set; }
        public int IdCabinet { get; set; }

        public string Description { get; set; } = string.Empty;  // 🔹 nouveau champ
    }
}


