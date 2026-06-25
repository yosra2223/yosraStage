using MediatR;
using SmartMed.Application.Metier.OrdonnanceMedicament.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.OrdonnanceMedicament.Commands
{
    // Command pour mettre à jour un médicament
    public record UpdateMedicamentCommand(int Id, UpdateMedicamentDto Medicament)
        : IRequest<MedicamentResponseDto?>;
}
