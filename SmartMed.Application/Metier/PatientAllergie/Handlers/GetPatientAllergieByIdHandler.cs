using AutoMapper;
using MediatR;
using SmartMed.Application.Metier.PatientAllergie.DTOs;
using SmartMed.Application.Metier.PatientAllergie.Interfaces;
using SmartMed.Application.Metier.PatientAllergie.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Handlers
{
    public class GetPatientAllergieByIdHandler
        : IRequestHandler<GetPatientAllergieByIdQuery, PatientAllergieDto>
    {
        private readonly IPatientAllergieRepository _service;
        private readonly IMapper _mapper;

        public GetPatientAllergieByIdHandler(IPatientAllergieRepository service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public async Task<PatientAllergieDto> Handle(GetPatientAllergieByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _service.GetByIdAsync(request.PatientAllergieId);

            if (entity == null)
                return null;

            // On map directement l'entité vers le DTO
            return _mapper.Map<PatientAllergieDto>(entity);
        }
    }
}
