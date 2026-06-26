using MediatR;
using SmartMed.Application.Metier.PatientBilan.DTOs;
using SmartMed.Application.Metier.PatientBilan.Interfaces;
using SmartMed.Application.Metier.PatientBilan.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientBilan.Handlers
{
    public class GetListBilansByConsultationQueryHandler : IRequestHandler<GetListBilansByConsultationQuery, IReadOnlyList<PatientBilanDto>>
    {
        private readonly IPatientBilanService _service;

        public GetListBilansByConsultationQueryHandler(IPatientBilanService service)
        {
            _service = service;
        }

        public async Task<IReadOnlyList<PatientBilanDto>> Handle(GetListBilansByConsultationQuery request, CancellationToken ct)
        {
            return await _service.ListByConsultationAsync(request.IdConsultation, ct);
        }
    }
}
