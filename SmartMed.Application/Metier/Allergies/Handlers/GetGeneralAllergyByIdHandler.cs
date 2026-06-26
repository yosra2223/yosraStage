using MediatR;
using SmartMed.Application.Metier.Allergies.DTOs;
using SmartMed.Application.Metier.Allergies.Interfaces;
using SmartMed.Application.Metier.Allergies.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Allergies.Handlers
{

  
        public class GetGeneralAllergyByIdHandler : IRequestHandler<GetGeneralAllergyByIdQuery, GeneralAllergyDto?>
        {
            private readonly IGeneralAllergyService _service;

            public GetGeneralAllergyByIdHandler(IGeneralAllergyService service)
            {
                _service = service;
            }

            public async Task<GeneralAllergyDto?> Handle(GetGeneralAllergyByIdQuery request, CancellationToken ct)
            {
                return await _service.GetByIdAsync(request.Id, ct);
            }
        }
    

}


