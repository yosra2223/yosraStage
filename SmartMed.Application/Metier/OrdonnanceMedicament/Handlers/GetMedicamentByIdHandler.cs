using MediatR;
using SmartMed.Application.Metier.OrdonnanceMedicament.Interfaces;
using SmartMed.Application.Metier.OrdonnanceMedicament.Queries;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.OrdonnanceMedicament.Handlers
{
    public class GetMedicamentByIdHandler
       : IRequestHandler<GetMedicamentByIdQuery, GeneralPatientOrdonnanceMedicament?>
    {
        private readonly IOrdonnanceMedicamentService _service;
        public GetMedicamentByIdHandler(IOrdonnanceMedicamentService service) => _service = service;

        public async Task<GeneralPatientOrdonnanceMedicament?> Handle(GetMedicamentByIdQuery request, CancellationToken ct)
        {
            return await _service.GetMedicamentByIdAsync(request.Id, ct);
        }
    }
}
