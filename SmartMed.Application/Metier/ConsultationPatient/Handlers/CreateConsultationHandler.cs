using MediatR;
using SmartMed.Application.Metier.ConsultationPatient.Commands;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Application.Metier.ConsultationPatient.Interfaces;


namespace SmartMed.Application.Metier.ConsultationPatient.Handlers
{
    public class CreateConsultationHandler : IRequestHandler<CreateConsultationCommand, int>
    {
        private readonly IPatientConsultationService _service;

        public CreateConsultationHandler(IPatientConsultationService service)
        {
            _service = service;
        }

        public async Task<int> Handle(CreateConsultationCommand request, CancellationToken cancellationToken)
        {
            var entity = new GeneralPatientConsultation
            {
                IdPatient = request.Consultation.IdPatient,
                IdMedecin = request.Consultation.IdMedecin,
                NomPatient = request.Consultation.NomPatient,
                NomMedecin = request.Consultation.NomMedecin,
                DateConsultation = request.Consultation.DateConsultation,
                Motif = request.Consultation.Motif,
                Conclusion = request.Consultation.Conclusion
            };

            return await _service.CreateAsync(entity, cancellationToken);
        }
    }
}
