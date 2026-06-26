using MediatR;
using SmartMed.Application.Metier.Allergies.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Allergies.Commands
{
    public record CreateGeneralAllergyCommand(CreateUpdateGeneralAllergyDto Dto, string? User) : IRequest<int>;
}
