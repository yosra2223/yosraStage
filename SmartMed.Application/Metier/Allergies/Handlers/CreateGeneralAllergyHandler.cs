using MediatR;
using SmartMed.Application.Metier.Allergies.Commands;
using SmartMed.Application.Metier.Allergies.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Allergies.Handlers
{
    
        public class CreateGeneralAllergyHandler : IRequestHandler<CreateGeneralAllergyCommand, int>
        {
            private readonly IGeneralAllergyService _service;

            public CreateGeneralAllergyHandler(IGeneralAllergyService service)
            {
                _service = service;
            }

            public async Task<int> Handle(CreateGeneralAllergyCommand request, CancellationToken ct)
            {
                return await _service.CreateAsync(request.Dto, request.User, ct);
            }
        }
    

}


