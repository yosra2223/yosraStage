using MediatR;
using SmartMed.Application.Metier.Consultations.DTOs;
using SmartMed.Application.Metier.Consultations.Exceptions;
using SmartMed.Application.Metier.Consultations.Interfaces;
using SmartMed.Application.Metier.Consultations.Queries;

namespace SmartMed.Application.Metier.Consultations.Handlers
{
    public class GetConsultationsByPatientIdQueryHandler
        : IRequestHandler<GetConsultationsByPatientIdQuery, List<GeneralConsultationDto>>
    {
        private readonly IConsultationService _service;

        public GetConsultationsByPatientIdQueryHandler(IConsultationService service)
        {
            _service = service;
        }

        public async Task<List<GeneralConsultationDto>> Handle(
            GetConsultationsByPatientIdQuery request,
            CancellationToken cancellationToken)
        {
            var consultations = await _service.GetByPatientIdAsync(request.PatientId);

            if (consultations == null || consultations.Count == 0)
                throw new ConsultationNotFoundException(request.PatientId,
                    $"Aucune consultation trouvée pour le patient {request.PatientId}");

            return consultations;
        }
    }
}
