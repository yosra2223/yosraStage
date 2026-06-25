using MediatR;
using SmartMed.Application.Metier.LettreMedecin.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.LettreMedecin.Commands
{
    public class UpdateLettreMedecinCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public LettreMedecinDto Lettre { get; set; }

        public UpdateLettreMedecinCommand(int id, LettreMedecinDto lettre)
        {
            Id = id;
            Lettre = lettre;
        }
    }
}
