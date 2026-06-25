using MediatR;
using SmartMed.Application.Metier.ExamenPhysique.DTOs;

namespace SmartMed.Application.Metier.ExamenPhysique.Queries
{
    public record GetExamenPhysiqueByMedecinQuery(int IdMedecin) : IRequest<IEnumerable<ExamenPhysiqueDto>>;
}
