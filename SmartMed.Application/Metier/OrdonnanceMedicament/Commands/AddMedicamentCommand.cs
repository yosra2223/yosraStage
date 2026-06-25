using MediatR;
using SmartMed.Application.Metier.OrdonnanceMedicament.DTOs;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.OrdonnanceMedicament.Commands
{
    // Ajouter un médicament à une ordonnance
    public record AddMedicamentCommand(int IdOrdonnance, CreateMedicamentDto Medicament)
     : IRequest<MedicamentResponseDto>;
}
