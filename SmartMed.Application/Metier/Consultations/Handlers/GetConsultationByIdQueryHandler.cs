using MediatR;
using SmartMed.Application.Metier.Consultations.DTOs;
using SmartMed.Application.Metier.Consultations.Exceptions;
using SmartMed.Application.Metier.Consultations.Interfaces;
using SmartMed.Application.Metier.Consultations.Queries;

namespace SmartMed.Application.Metier.Consultations.Handlers
{
    public class GetConsultationByIdQueryHandler : IRequestHandler<GetConsultationByIdQuery, GeneralConsultationDto?>
    {
        private readonly IConsultationService _service;

        public GetConsultationByIdQueryHandler(IConsultationService service)
        {
            _service = service;
        }

        public async Task<GeneralConsultationDto?> Handle(GetConsultationByIdQuery request, CancellationToken cancellationToken)
        {
            var dto = await _service.GetByIdAsync(request.Id);

            if (dto == null)
                throw new ConsultationNotFoundException(request.Id);

            return dto;
        }

    }
}
