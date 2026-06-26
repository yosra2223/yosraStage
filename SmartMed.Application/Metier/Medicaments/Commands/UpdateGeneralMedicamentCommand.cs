using MediatR;
using SmartMed.Application.Metier.Medicaments.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Medicaments.Commands
{
    public record UpdateGeneralMedicamentCommand(int Id, CreateUpdateGeneralMedicamentDto Dto, string? User) : IRequest<bool>;
}
