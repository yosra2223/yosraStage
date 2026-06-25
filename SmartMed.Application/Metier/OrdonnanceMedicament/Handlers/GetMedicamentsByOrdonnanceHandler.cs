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
    public class GetMedicamentsByOrdonnanceHandler
          : IRequestHandler<GetMedicamentsByOrdonnanceQuery, IEnumerable<GeneralPatientOrdonnanceMedicament>>
    {
        private readonly IOrdonnanceMedicamentService _service;
        public GetMedicamentsByOrdonnanceHandler(IOrdonnanceMedicamentService service) => _service = service;

        public async Task<IEnumerable<GeneralPatientOrdonnanceMedicament>> Handle(GetMedicamentsByOrdonnanceQuery request, CancellationToken ct)
        {
            return await _service.GetMedicamentsByOrdonnanceAsync(request.IdOrdonnance, ct);
        }
    }
}
