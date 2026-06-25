using MediatR;
using SmartMed.Application.Metier.GeneralUnit.Commands;
using SmartMed.Application.Metier.GeneralUnit.Interfaces;

namespace SmartMed.Application.Metier.GeneralUnit.Handlers
{
    public class DeleteUnitHandler : IRequestHandler<DeleteUnitCommand, bool>
    {
        private readonly IUnitService _service;

        public DeleteUnitHandler(IUnitService service)
            => _service = service;

        public async Task<bool> Handle(DeleteUnitCommand request, CancellationToken cancellationToken)
        {
            return await _service.DeleteAsync(request.Id);
        }
    }
}
