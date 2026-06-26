using MediatR;
using SmartMed.Application.Metier.Medicaments.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Medicaments.Queries
{
    public record GetAllGeneralMedicamentsQuery(bool includeArchived) : IRequest<IReadOnlyList<GeneralMedicamentDto>>;
}
