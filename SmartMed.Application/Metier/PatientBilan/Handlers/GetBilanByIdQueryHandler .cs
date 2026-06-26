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
    public class GetBilanByIdQueryHandler : IRequestHandler<GetBilanByIdQuery, PatientBilanDto?>
    {
        private readonly IPatientBilanService _service;

        public GetBilanByIdQueryHandler(IPatientBilanService service)
        {
            _service = service;
        }

        public async Task<PatientBilanDto?> Handle(GetBilanByIdQuery request, CancellationToken ct)
        {
            return await _service.GetByIdAsync(request.Id, ct);
        }
    }
}