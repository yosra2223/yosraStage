using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Medicaments.Commands
{
    public record ArchiveGeneralMedicamentCommand(int Id, string? User) : IRequest<bool>;
}
