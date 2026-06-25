using MediatR;
using SmartMed.Application.Metier.LettreMedecin.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.LettreMedecin.Queries
{
    public record GetLettreByIdQuery(int Id) : IRequest<LettreMedecinDto?>;
}
