using MediatR;
using SmartMed.Application.Metier.HistoriqueMedical.Interface;
using SmartMed.Application.Metier.HistoriqueMedical.Queries;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.HistoriqueMedical.Handlers
{
    public class GetHistoriquesByPatientHandler
        : IRequestHandler<GetHistoriquesByPatientQuery, List<GeneralPatientHistoriqueMedical>>
    {
        private readonly IHistoriqueMedicalService _service;

        public GetHistoriquesByPatientHandler(IHistoriqueMedicalService service)
        {
            _service = service;
        }

        public async Task<List<GeneralPatientHistoriqueMedical>> Handle(
            GetHistoriquesByPatientQuery request,
            CancellationToken cancellationToken)
        {
            return await _service.GetByPatientAsync(
                request.IdPatient
                );
        }
    }
}
