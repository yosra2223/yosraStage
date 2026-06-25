using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.Chat.Commands;
using SmartMed.Application.Metier.Chat.Queries;
using SmartMedIA.Application.Metier.Chat.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartMed.WebApi.Controllers.Chat
{
    [ApiController]
    [Route("api/Chat")]
    [ApiExplorerSettings(GroupName = "Chat")]
    [Tags("Chat Management")]
    public class ChatController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ChatController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // === Commands ===

        /// <summary>
        /// Envoie un nouveau message dans une conversation.
        /// </summary>
        [HttpPost("send")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<long>> SendMessage([FromBody] SendMessageDto dto)
        {
            var idMessage = await _mediator.Send(new SendMessageCommand(dto));
            return Ok(idMessage);
        }

        /// <summary>
        /// Marque un message comme lu par un médecin.
        /// </summary>
        [HttpPut("read/{idMessage}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> MarkMessageRead(long idMessage, [FromQuery] int idMedecinReader)
        {
            await _mediator.Send(new MarkMessageReadCommand(idMessage, idMedecinReader));
            return Ok(new { success = true });
        }

        /// <summary>
        /// Supprime un message côté médecin source.
        /// </summary>
        [HttpDelete("source/{idMessage}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteMessageBySource(long idMessage, [FromQuery] int idMedecinSource)
        {
            await _mediator.Send(new DeleteMessageBySourceCommand(idMessage, idMedecinSource));
            return Ok(new { success = true });
        }

        /// <summary>
        /// Supprime un message côté médecin destinataire.
        /// </summary>
        [HttpDelete("dest/{idMessage}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteMessageByDest(long idMessage, [FromQuery] int idMedecinDest)
        {
            await _mediator.Send(new DeleteMessageByDestCommand(idMessage, idMedecinDest));
            return Ok(new { success = true });
        }

        /// <summary>
        /// Bloque un médecin dans une conversation.
        /// </summary>
        [HttpPost("block")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> BlockMedecin([FromQuery] int idMedecinSource, [FromQuery] int idMedecinTarget, [FromQuery] string motif)
        {
            await _mediator.Send(new BlockMedecinCommand(idMedecinSource, idMedecinTarget, motif));
            return Ok(new { success = true });
        }

        /// <summary>
        /// Débloque un médecin dans une conversation.
        /// </summary>
        [HttpPost("unblock")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UnblockMedecin([FromQuery] int idMedecinSource, [FromQuery] int idMedecinTarget)
        {
            await _mediator.Send(new UnblockMedecinCommand(idMedecinSource, idMedecinTarget));
            return Ok(new { success = true });
        }

        // === Queries ===

        /// <summary>
        /// Récupère tous les messages d'une conversation.
        /// </summary>
        [HttpGet("conversation/{idConversation}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<ChatMessageDto>>> GetConversationMessages(long idConversation)
        {
            var messages = await _mediator.Send(new GetConversationMessagesQuery(idConversation));
            return Ok(messages);
        }

        /// <summary>
        /// Récupère les messages non lus d'un médecin.
        /// </summary>
        [HttpGet("unread/{idMedecinDest}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ChatMessageDto>>> GetUnreadMessages(int idMedecinDest)
        {
            var messages = await _mediator.Send(new GetUnreadMessagesQuery(idMedecinDest));
            return Ok(messages);
        }

        /// <summary>
        /// Récupère les notifications d'un médecin.
        /// </summary>
        [HttpGet("notifications/{idMedecinDest}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<NotificationDto>>> GetNotifications(int idMedecinDest)
        {
            var notifications = await _mediator.Send(new GetNotificationsQuery(idMedecinDest));
            return Ok(notifications);
        }

        /// <summary>
        /// Récupère les détails d'une conversation.
        /// </summary>
        [HttpGet("conversation/details/{idConversation}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ConversationDto>> GetConversationById(long idConversation)
        {
            var conversation = await _mediator.Send(new GetConversationMessagesQuery(idConversation));
            return Ok(conversation);
        }
    }
}

