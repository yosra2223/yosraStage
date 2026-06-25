using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.OrdonnanceMedicament.Commands
{
    // Command pour supprimer un médicament
    public record DeleteMedicamentCommand(int Id)
        : IRequest<bool>;
}
