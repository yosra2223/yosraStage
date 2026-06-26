using MediatR;
using SmartMed.Application.Metier.Medicaments.Commands;
using SmartMed.Application.Metier.Medicaments.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Medicaments.Handlers
{
 
        public class ArchiveGeneralMedicamentHandler : IRequestHandler<ArchiveGeneralMedicamentCommand, bool>
        {
            private readonly IGeneralMedicamentService _service;

            public ArchiveGeneralMedicamentHandler(IGeneralMedicamentService service)
            {
                _service = service;
            }

            public async Task<bool> Handle(ArchiveGeneralMedicamentCommand request, CancellationToken cancellationToken)
            {
                return await _service.ArchiveAsync(request.Id, request.User, cancellationToken);
            }
        }
    

}
