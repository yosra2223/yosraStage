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
    public class GetListBilansByMedecinQueryHandler : IRequestHandler<GetListBilansByMedecinQuery, IReadOnlyList<PatientBilanDto>>
    {
        private readonly IPatientBilanService _service;

        public GetListBilansByMedecinQueryHandler(IPatientBilanService service)
        {
            _service = service;
        }

        public async Task<IReadOnlyList<PatientBilanDto>> Handle(GetListBilansByMedecinQuery request, CancellationToken ct)
        {
            return await _service.ListByMedecinAsync(request.IdMedecin, ct);
        }
    }
}