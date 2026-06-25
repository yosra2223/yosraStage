using MediatR;
using SmartMed.Application.Metier.HistoriqueMedical.Interface;
using SmartMed.Application.Metier.HistoriqueMedical.Queries;
using SmartMed.Domain.Entities.DataMetier;

namespace SmartMed.Application.Metier.HistoriqueMedical.Handlers
{
    public class GetHistoriquesByConsultationHandler
        : IRequestHandler<GetHistoriquesByConsultationQuery, List<GeneralPatientHistoriqueMedical>>
    {
        private readonly IHistoriqueMedicalService _service;

        public GetHistoriquesByConsultationHandler(IHistoriqueMedicalService service)
        {
            _service = service;
        }

        public async Task<List<GeneralPatientHistoriqueMedical>> Handle(
            GetHistoriquesByConsultationQuery request,
            CancellationToken cancellationToken)
        {
            return await _service.GetByConsultationAsync(request.IdConsultation);
        }
    }
}
