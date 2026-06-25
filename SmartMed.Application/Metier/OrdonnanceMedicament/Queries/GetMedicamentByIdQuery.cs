using MediatR;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.OrdonnanceMedicament.Queries
{
    // Lire un médicament par Id
    public record GetMedicamentByIdQuery(int Id)
        : IRequest<GeneralPatientOrdonnanceMedicament?>;
}
