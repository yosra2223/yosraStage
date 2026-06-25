using MediatR;
using SmartMed.Application.Metier.ExamenPhysique.DTOs;

namespace SmartMed.Application.Metier.ExamenPhysique.Queries
{
    public record GetExamenPhysiqueByPatientQuery(int IdPatient) : IRequest<IEnumerable<ExamenPhysiqueDto>>;
}
