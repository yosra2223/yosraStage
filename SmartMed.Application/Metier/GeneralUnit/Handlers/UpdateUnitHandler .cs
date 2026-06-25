using MediatR;
using SmartMed.Application.Metier.GeneralUnit.Commands;
using SmartMed.Application.Metier.GeneralUnit.DTOs;
using SmartMed.Application.Metier.GeneralUnit.Interfaces;

namespace SmartMed.Application.Metier.GeneralUnit.Handlers
{
    public class UpdateUnitHandler : IRequestHandler<UpdateUnitCommand, bool>
    {
        private readonly IUnitService _service;

        public UpdateUnitHandler(IUnitService service)
            => _service = service;

        public async Task<bool> Handle(UpdateUnitCommand request, CancellationToken cancellationToken)
        {
            var dto = new UnitDto
            {
                Unit = request.Libelle,
                Description = request.Description
            };

            return await _service.UpdateAsync(request.Id, dto);
        }
    }
}
