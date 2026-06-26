using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Allergies.Commands
{
    public record ArchiveGeneralAllergyCommand(int Id, string? User) : IRequest<bool>;
}
