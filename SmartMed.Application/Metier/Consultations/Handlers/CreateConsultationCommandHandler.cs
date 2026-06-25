using MediatR;
using SmartMed.Application.Metier.Consultations.Commands;
using SmartMed.Application.Metier.Consultations.Exceptions;
using SmartMed.Application.Metier.Consultations.Interfaces;

namespace SmartMed.Application.Metier.Consultations.Handlers
{
    public class CreateConsultationCommandHandler : IRequestHandler<CreateConsultationCommand, int>
    {
        private readonly IConsultationService _service;

        public CreateConsultationCommandHandler(IConsultationService service)
        {
            _service = service;
        }

        public async Task<int> Handle(CreateConsultationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return await _service.CreateAsync(request);
            }
            catch (ConsultationConflictException ex)
            {
                throw;
            }
            catch (ConsultationNotFoundException ex)
            {
                throw;
            }
        }
    }
}
