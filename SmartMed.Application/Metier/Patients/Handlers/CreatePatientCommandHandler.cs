using MediatR;
using SmartMed.Application.Authentication.Register;
using SmartMed.Application.Metier.Cabinets.Interfaces;
using SmartMed.Application.Metier.Patients.Commands;
using SmartMed.Application.Metier.Patients.Interfaces;

namespace SmartMed.Application.Metier.Patients.Handlers
{
    public class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, int>
    {
        private readonly IGeneralPatientService _service;
        private readonly ICabinetService _cabinetService;

        public CreatePatientCommandHandler(IGeneralPatientService service, ICabinetService cabinetService)
        {
            _service = service;
            _cabinetService = cabinetService;
        }

        public async Task<int> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
        {

            if ((!request.Dto.Id_Cabinet.HasValue) || (request.Dto.Id_Cabinet <= 0))
                throw new RegistrationException("Le cabinet est obligatoire.", errorCode: 1001);

            var cabinet = await _cabinetService.GetByIdAsync(request.Dto.Id_Cabinet.Value);
            if (cabinet == null)
                throw new RegistrationException("Le cabinet spécifié n'existe pas.", errorCode: 1002);

            return await _service.CreateAsync(request.Dto);
        }
    }
}
