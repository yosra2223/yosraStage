using MediatR;
using SmartMed.Application.Metier.GeneralUnit.DTOs;

namespace SmartMed.Application.Metier.GeneralUnit.Queries
{
    public class GetUnitByIdQuery : IRequest<UnitDto?>
    {
        public int Id { get; }

        public GetUnitByIdQuery(int id)
        {
            Id = id;
        }
    }
}
