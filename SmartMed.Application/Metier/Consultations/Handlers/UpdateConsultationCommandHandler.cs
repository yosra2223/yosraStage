using MediatR;
using SmartMed.Application.Metier.Consultations.Commands;
using SmartMed.Application.Metier.Consultations.Exceptions;
using SmartMed.Application.Metier.Consultations.Interfaces;

namespace SmartMed.Application.Metier.Consultations.Handlers
{
    public class UpdateConsultationCommandHandler : IRequestHandler<UpdateConsultationCommand, bool>
    {
        private readonly IConsultationService _service;

        public UpdateConsultationCommandHandler(IConsultationService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(UpdateConsultationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return await _service.UpdateAsync(request);
            }
            catch (ConsultationNotFoundException ex)
            {
                throw;
            }
            catch (ConsultationConflictException ex)
            {
                throw;
            }
        }
    }
}
