using MediatR;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.OrdonnanceMedicament.Queries
{
    // Lister les médicaments d’une ordonnance
    public record GetMedicamentsByOrdonnanceQuery(int IdOrdonnance)
        : IRequest<IEnumerable<GeneralPatientOrdonnanceMedicament>>;
}
