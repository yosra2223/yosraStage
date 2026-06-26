using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.MedicalInformation.Commands
{
   
        /// <summary>
        /// Commande pour mettre à jour une information médicale existante.
        /// </summary>
        public record UpdateMedicalInformationCommand(int Id, string Label, int IdCabinet) : IRequest<Unit>;
    

}
