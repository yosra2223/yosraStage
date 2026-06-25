using MediatR;
using SmartMed.Application.Metier.ExamenPhysique.DTOs;

namespace SmartMed.Application.Metier.ExamenPhysique.Queries
{
    public record GetExamenPhysiqueByIdQuery(int Id) : IRequest<ExamenPhysiqueDto>;
}
