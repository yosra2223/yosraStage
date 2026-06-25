using MediatR;
using SmartMed.Application.Metier.Cabinets.Commands;
using SmartMed.Application.Metier.Cabinets.DTOs;
using SmartMed.Application.Metier.Cabinets.Exceptions;
using SmartMed.Application.Metier.Cabinets.Interfaces;

namespace SmartMed.Application.Metier.Cabinets.Handlers
{
    public class UpdateCabinetCommandHandler : IRequestHandler<UpdateCabinetCommand, bool>
    {
        private readonly ICabinetService _service;

        public UpdateCabinetCommandHandler(ICabinetService service) => _service = service;

        public async Task<bool> Handle(UpdateCabinetCommand request, CancellationToken cancellationToken)
        {
            var dto = new CabinetDto
            {
                Id = request.Id,
                Id_Speciality = request.Id_Speciality,
                Name = request.Name,
                Adresse = request.Adresse,
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                TvaNumber = request.TvaNumber,
                DefaultConsultationPrice = request.DefaultConsultationPrice,
                DefaultCurrency = request.DefaultCurrency,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Description = request.Description,
                Enabled = request.Enabled
            };

            var success = await _service.UpdateAsync(dto);
            if (!success)
                throw new CabinetNotFoundException(request.Id, $"Impossible de mettre à jour : cabinet {request.Id} introuvable.");

            return true;
        }
    }
}
