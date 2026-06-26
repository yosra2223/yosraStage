using MediatR;
using SmartMed.Application.Metier.PatientAllergie.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Commands
{
    public class CreatePatientAllergieCommand : IRequest<int>
    {
        public PatientAllergieDto Allergie { get; set; }

      /*  public CreatePatientAllergieCommand(PatientAllergieDto dto)
        {
            Allergie = dto;
        }*/
    }
}
