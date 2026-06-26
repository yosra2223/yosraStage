using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.MedicalInformation.Commands
{
 
        /// <summary>
        /// Commande pour supprimer ou archiver une information médicale.
        /// </summary>
        public record DeleteOrArchiveMedicalInformationCommand(int Id, bool Archive) : IRequest<Unit>;
    

}
