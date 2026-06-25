using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Cabinets.Commands
{
    public class DeleteCabinetCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public DeleteCabinetCommand(int id) => Id = id;
    }

}
