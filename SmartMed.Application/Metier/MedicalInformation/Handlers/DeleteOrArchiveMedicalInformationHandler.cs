using MediatR;
using SmartMed.Application.Metier.MedicalInformation.Commands;
using SmartMed.Application.Metier.MedicalInformation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.MedicalInformation.Handlers
{
 
        /// <summary>
        /// Handler CQRS pour supprimer ou archiver une information médicale.
        /// Délègue la logique métier au service IMedicalInformationService.
        /// </summary>
        public class DeleteOrArchiveMedicalInformationHandler : IRequestHandler<DeleteOrArchiveMedicalInformationCommand, Unit>
        {
            private readonly IMedicalInformationService _service;

            public DeleteOrArchiveMedicalInformationHandler(IMedicalInformationService service)
            {
                _service = service;
            }

            public async Task<Unit> Handle(DeleteOrArchiveMedicalInformationCommand request, CancellationToken cancellationToken)
            {
                await _service.DeleteOrArchiveAsync(request.Id, request.Archive, user: null, ct: cancellationToken);
                return Unit.Value;
            }
        }
    




}
