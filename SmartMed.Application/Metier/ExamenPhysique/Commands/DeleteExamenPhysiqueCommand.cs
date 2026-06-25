using MediatR;

namespace SmartMed.Application.Metier.ExamenPhysique.Commands
{
    public record DeleteExamenPhysiqueCommand(int Id) : IRequest<Unit>;
}
