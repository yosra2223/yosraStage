using MediatR;
using SmartMed.Application.Metier.Patients.Exceptions;
using SmartMed.Application.Metier.Patients.Interfaces;
using SmartMed.Application.Metier.RendezVous.Commands;
using SmartMed.Application.Metier.RendezVous.DTOs;
using SmartMed.Application.Metier.RendezVous.Exceptions;
using SmartMed.Application.Metier.RendezVous.Interfaces;
using SmartMed.Application.Metier.RendezVous.Queries;


namespace SmartMed.Application.Metier.RendezVous.Handlers
{
    public class CreateRendezVousCommandHandler : IRequestHandler<CreateRendezVousCommand, int>
    {
      
        private readonly IRendezVousService _service;
        private readonly IGeneralPatientService _generalPatient;

        public CreateRendezVousCommandHandler(
            IRendezVousService service,
            IGeneralPatientService generalPatient)
        {
            _service = service;
            _generalPatient = generalPatient;
        }
        public async Task<int> Handle(CreateRendezVousCommand request, CancellationToken cancellationToken)
        {

            var dto = new RendezVousDto
            {
                IdPatient = request.IdPatient,
                IdCabinet = request.IdCabinet,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Note = request.Note,
                Closed = false
            };

            var patient = await _generalPatient.GetByIdAsync(request.IdPatient);
            if (patient == null)
                throw new PatientNotFoundException(request.IdPatient);

            return await _service.CreateAsync(dto);
        }
    }
    public class UpdateRendezVousCommandHandler : IRequestHandler<UpdateRendezVousCommand, bool>
    {
        private readonly IRendezVousService _service;

        public UpdateRendezVousCommandHandler(IRendezVousService service)
            => _service = service;

        public async Task<bool> Handle(UpdateRendezVousCommand request, CancellationToken cancellationToken)
        {
            var dto = new RendezVousDto
            {
                Id = request.Id,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Note = request.Note,
                Closed = request.Closed
            };

            var success = await _service.UpdateAsync(dto);

            if (!success)
                throw new RendezVousNotFoundException(request.Id);

            return true;
        }
    }
    public class CancelRendezVousCommandHandler : IRequestHandler<CancelRendezVousCommand, bool>
    {
        private readonly IRendezVousService _service;
        public CancelRendezVousCommandHandler(IRendezVousService service) => _service = service;

        public async Task<bool> Handle(CancelRendezVousCommand request, CancellationToken cancellationToken)
        {
            var success = await _service.CancelAsync(request.Id);
            if (!success) throw new RendezVousNotFoundException(request.Id);
            return true;
        }
    }
    public class GetRendezVousByIdQueryHandler : IRequestHandler<GetRendezVousByIdQuery, RendezVousDto?>
    {
        private readonly IRendezVousService _service;
        public GetRendezVousByIdQueryHandler(IRendezVousService service) => _service = service;

        public async Task<RendezVousDto?> Handle(GetRendezVousByIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(request.Id);
            if (result == null) throw new RendezVousNotFoundException(request.Id);
            return result;
        }
    }
    public class GetAllRendezVousQueryHandler : IRequestHandler<GetAllRendezVousQuery, List<RendezVousDto>>
    {
        private readonly IRendezVousService _service;
        public GetAllRendezVousQueryHandler(IRendezVousService service) => _service = service;

        public async Task<List<RendezVousDto>> Handle(GetAllRendezVousQuery request, CancellationToken cancellationToken)
            => await _service.GetAllAsync();
    }
    public class GetRendezVousByPatientQueryHandler : IRequestHandler<GetRendezVousByPatientQuery, List<RendezVousDto>>
    {
        private readonly IRendezVousService _service;
        public GetRendezVousByPatientQueryHandler(IRendezVousService service) => _service = service;

        public async Task<List<RendezVousDto>> Handle(GetRendezVousByPatientQuery request, CancellationToken cancellationToken)
            => await _service.GetByPatientAsync(request.IdPatient);
    }
    public class GetRendezVousByCabinetQueryHandler : IRequestHandler<GetRendezVousByCabinetQuery, List<RendezVousDto>>
    {
        private readonly IRendezVousService _service;
        public GetRendezVousByCabinetQueryHandler(IRendezVousService service) => _service = service;

        public async Task<List<RendezVousDto>> Handle(GetRendezVousByCabinetQuery request, CancellationToken cancellationToken)
            => await _service.GetByCabinetAsync(request.IdCabinet);
    }
}
