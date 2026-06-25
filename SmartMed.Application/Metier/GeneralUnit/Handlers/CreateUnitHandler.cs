using MediatR;
using SmartMed.Application.Metier.GeneralUnit.Commands;
using SmartMed.Application.Metier.GeneralUnit.DTOs;
using SmartMed.Application.Metier.GeneralUnit.Interfaces;

namespace SmartMed.Application.Metier.GeneralUnit.Handlers
{
    public class CreateUnitCommandHandler : IRequestHandler<CreateUnitCommand, int>
    {
        private readonly IUnitService _service;

        public CreateUnitCommandHandler(IUnitService service)
            => _service = service;

        public async Task<int> Handle(CreateUnitCommand request, CancellationToken cancellationToken)
        {
            var dto = new UnitDto
            {
                Unit = request.Libelle,          // 🔥 adaptatiooon !
                Description = request.Description,  // 🔹 pris depuis le command
                IdCabinet = request.IdCabinet
            };

            var created = await _service.CreateAsync(dto);

            return created.Id;
        }
    }
}
