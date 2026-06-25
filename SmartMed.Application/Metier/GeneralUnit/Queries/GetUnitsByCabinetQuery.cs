using MediatR;
using SmartMed.Application.Metier.GeneralUnit.DTOs;
using SmartMed.Domain.Entities.DataMetier;
using MediatR;
using SmartMed.Application.Metier.GeneralUnit.DTOs;
using System.Collections.Generic;

namespace SmartMed.Application.Metier.GeneralUnit.Queries
{
    public record GetUnitsByCabinetQuery(int IdCabinet)
        : IRequest<IEnumerable<UnitDto>>;
}
