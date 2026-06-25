using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.Message.Commands;
using SmartMed.Application.Metier.Message.DTOs;
using SmartMed.Application.Metier.Message.Queries;
using SmartMed.Domain.Entities.DataMetier;

namespace SmartMed.WebApi.Controllers.Message
{
    [ApiController]
    [Route("api/message")]
    [ApiExplorerSettings(GroupName = "message")]
    [Tags("message")]
    public class MessageController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MessageController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Envoie un nouveau message avec ou sans pièces jointes.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> SendMessage([FromBody] CreateMessageDto message)
        {
            var command = new SendMessageCommand(message);
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetMessageById), new { id = result.Id }, result);
        }

        /// <summary>
        /// Récupère un message par son identifiant (avec pièces jointes).
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMessageById(int id)
        {
            var result = await _mediator.Send(new GetMessageByIdQuery(id));
            if (result == null) return NotFound();
            return Ok(result);
        }

        /// <summary>
        /// Liste les messages reçus par un médecin (Inbox).
        /// </summary>
        [HttpGet("inbox/{idDestinataire}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetInbox(int idDestinataire, [FromQuery] string? statut, [FromQuery] string? priorite)
        {
            var result = await _mediator.Send(new GetInboxQuery(idDestinataire, statut, priorite));
            return Ok(result);
        }

        /// <summary>
        /// Liste les messages envoyés par un médecin (Sent).
        /// </summary>
        [HttpGet("sent/{idExpediteur}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSent(int idExpediteur)
        {
            var result = await _mediator.Send(new GetSentQuery(idExpediteur));
            return Ok(result);
        }

        /// <summary>
        /// Marque un message comme lu.
        /// </summary>
        [HttpPut("{id}/read")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var success = await _mediator.Send(new MarkMessageAsReadCommand(id));
            if (!success) return NotFound();
            return Ok(new { success = true });
        }

        /// <summary>
        /// Ajoute une pièce jointe à un message existant.
        /// </summary>
        [HttpPost("{id}/attachments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddAttachment(int id, [FromBody] GeneralMessageAttachment attachment)
        {
            var result = await _mediator.Send(new AddAttachmentCommand(id, attachment));
            return Ok(result);
        }

        /// <summary>
        /// Supprime une pièce jointe spécifique d’un message.
        /// </summary>
        [HttpDelete("{id}/attachments/{attachmentId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAttachment(int id, int attachmentId)
        {
            var success = await _mediator.Send(new DeleteAttachmentCommand(id, attachmentId));
            if (!success) return NotFound();
            return Ok(new { success = true });
        }

        /// <summary>
        /// Supprime un message et toutes ses pièces jointes.
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var success = await _mediator.Send(new DeleteMessageCommand(id));
            if (!success) return NotFound();
            return Ok(new { success = true });
        }
    }
}

