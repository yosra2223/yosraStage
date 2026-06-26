using MediatR;
using SmartMed.Application.Metier.Allergies.Commands;
using SmartMed.Application.Metier.Allergies.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Allergies.Handlers
{

        public class ArchiveGeneralAllergyHandler : IRequestHandler<ArchiveGeneralAllergyCommand, bool>
        {
            private readonly IGeneralAllergyService _service;

            public ArchiveGeneralAllergyHandler(IGeneralAllergyService service)
            {
                _service = service;
            }

            public async Task<bool> Handle(ArchiveGeneralAllergyCommand request, CancellationToken cancellationToken)
            {
                await _service.ArchiveAsync(request.Id, request.User, cancellationToken);
                return true;
            }
        }
    

}


