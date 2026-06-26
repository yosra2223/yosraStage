using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.MedicalInformation.Commands
{
 
        /// <summary>
        /// Commande pour créer une nouvelle information médicale.
        /// </summary>
        public record CreateMedicalInformationCommand(string Label, int IdCabinet) : IRequest<int>;
    

}
