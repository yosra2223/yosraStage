using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.LettreMedecin.Commands
{
    public class DeleteLettreMedecinCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
