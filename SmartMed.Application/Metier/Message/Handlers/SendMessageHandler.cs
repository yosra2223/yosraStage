using MediatR;
using Microsoft.Extensions.Logging;
using SmartMed.Application.Metier.Message.Commands;
using SmartMed.Application.Metier.Message.Exceptions;
using SmartMed.Application.Metier.Message.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Message.Handlers
{
    
        public class SendMessageHandler : IRequestHandler<SendMessageCommand, GeneralMessage>
        {
            private readonly IMessageService _service;
            private readonly ILogger<SendMessageHandler> _logger;

            public SendMessageHandler(IMessageService service, ILogger<SendMessageHandler> logger)
            {
                _service = service;
                _logger = logger;
            }

            public async Task<GeneralMessage> Handle(SendMessageCommand request, CancellationToken cancellationToken)
            {
                // Mapper DTO → Entity
                var message = new GeneralMessage
                {
                    IdExpediteur = request.Message.IdExpediteur,
                    IdDestinataire = request.Message.IdDestinataire,
                    Sujet = request.Message.Sujet,
                    CorpsMessage = request.Message.CorpsMessage,
                    TypeMessage = request.Message.TypeMessage,
                    Priorite = request.Message.Priorite,
                    LienConsultation = request.Message.LienConsultation,
                    LienPatient = request.Message.LienPatient
                };

                var attachments = request.Message.Attachments?.Select(a => new GeneralMessageAttachment
                {
                    NomFichier = a.NomFichier,
                    CheminFichier = a.CheminFichier,
                    TypeFichier = a.TypeFichier
                });

                var result = await _service.SendMessageAsync(message, attachments);

                _logger.LogInformation("Message {MessageId} envoyé par {Expediteur} à {Destinataire}",
                    result.Id, result.IdExpediteur, result.IdDestinataire);

                return result;
            }
        }
    
}
