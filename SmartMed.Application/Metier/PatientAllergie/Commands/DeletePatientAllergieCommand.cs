using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Commands
{
    public class DeletePatientAllergieCommand : IRequest<bool>
    {
        public int Id { get; }

        public DeletePatientAllergieCommand(int id)
        {
            Id = id;
        }
    }
}
