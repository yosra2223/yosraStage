using MediatR;

namespace SmartMed.Application.Metier.GeneralUnit.Commands
{
    public class DeleteUnitCommand : IRequest<bool>
    {
        public int Id { get; }

        public DeleteUnitCommand(int id)
        {
            Id = id;
        }
    }
}
