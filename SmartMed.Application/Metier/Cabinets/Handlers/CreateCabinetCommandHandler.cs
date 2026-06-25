using MediatR;
using SmartMed.Application.Metier.Cabinets.Commands;
using SmartMed.Application.Metier.Cabinets.DTOs;
using SmartMed.Application.Metier.Cabinets.Interfaces;

namespace SmartMed.Application.Metier.Cabinets.Handlers
{
    public class CreateCabinetCommandHandler : IRequestHandler<CreateCabinetCommand, int>
    {
        private readonly ICabinetService _service;

        public CreateCabinetCommandHandler(ICabinetService service) => _service = service;

        public async Task<int> Handle(CreateCabinetCommand request, CancellationToken cancellationToken)
        {
            var dto = new CabinetDto
            {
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

            return await _service.CreateAsync(dto);
        }
    }

}
