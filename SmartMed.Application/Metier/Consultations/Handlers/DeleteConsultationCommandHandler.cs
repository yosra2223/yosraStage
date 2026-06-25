using MediatR;
using SmartMed.Application.Metier.Consultations.Commands;
using SmartMed.Application.Metier.Consultations.Exceptions;
using SmartMed.Application.Metier.Consultations.Interfaces;

namespace SmartMed.Application.Metier.Consultations.Handlers
{
    public class DeleteConsultationCommandHandler : IRequestHandler<DeleteConsultationCommand, bool>
    {
        private readonly IConsultationService _service;

        public DeleteConsultationCommandHandler(IConsultationService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(DeleteConsultationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return await _service.DeleteAsync(request.Id);
            }
            catch (ConsultationNotFoundException ex)
            {
                throw;
            }
        }
    }
}
