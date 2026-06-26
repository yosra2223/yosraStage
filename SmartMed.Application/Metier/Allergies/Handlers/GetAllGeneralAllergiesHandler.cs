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

 
        public class GetAllGeneralAllergiesHandler : IRequestHandler<GetAllGeneralAllergiesQuery, IReadOnlyList<GeneralAllergyDto>>
        {
            private readonly IGeneralAllergyService _service;

            public GetAllGeneralAllergiesHandler(IGeneralAllergyService service)
            {
                _service = service;
            }

            public async Task<IReadOnlyList<GeneralAllergyDto>> Handle(GetAllGeneralAllergiesQuery request, CancellationToken ct)
            {
                return await _service.ListAllAsync(request.IncludeArchived, ct);
            }
        }
    

}


