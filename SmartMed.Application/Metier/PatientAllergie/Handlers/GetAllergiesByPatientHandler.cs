using MediatR;
using SmartMed.Application.Metier.PatientAllergie.DTOs;
using SmartMed.Application.Metier.PatientAllergie.Queries;
using SmartMed.Application.Metier.PatientAllergie.Interfaces;
using AutoMapper;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Handlers
{
    public class GetAllergiesByPatientHandler
        : IRequestHandler<GetAllergiesByPatientQuery, List<PatientAllergieDto>>
    {
        private readonly IPatientAllergieRepository _service;
        private readonly IMapper _mapper;

        public GetAllergiesByPatientHandler(IPatientAllergieRepository service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public async Task<List<PatientAllergieDto>> Handle(GetAllergiesByPatientQuery request, CancellationToken cancellationToken)
        {
            var allergies = await _service.GetByPatientAsync(request.PatientId);

            // Map les entités vers les DTOs
            return _mapper.Map<List<PatientAllergieDto>>(allergies);
        }
    }
}
