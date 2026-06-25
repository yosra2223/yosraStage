using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.Note.Commands;
using SmartMed.Application.Metier.Note.DTOs;
using SmartMed.Application.Metier.Note.Queries;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartMed.WebApi.Controllers.Notes
{
    [ApiController]
    [Route("api/Notes")]
    [ApiExplorerSettings(GroupName = "Notes")]
    [Tags("Notes")]
    public class NotesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public NotesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// CrÃ©e une nouvelle note et retourne son Id.
        /// </summary>
        /// <param name="command">Commande de crÃ©ation de note</param>
        /// <returns>Id de la note crÃ©Ã©e</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> Create([FromBody] CreateNoteCommand command)
        {
            var noteId = await _mediator.Send(command);
            return Ok(noteId);
        }

        /// <summary>
        /// RÃ©cupÃ¨re une note par son Id.
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(NoteDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<NoteDto>> GetById(int id, [FromQuery] int currentUserId)
        {
            var query = new GetNoteByIdQuery(id, currentUserId);
            var note = await _mediator.Send(query);
            return Ok(note);
        }

        /// <summary>
        /// RÃ©cupÃ¨re toutes les notes liÃ©es Ã  un utilisateur.
        /// </summary>
        [HttpGet("user/{idUser}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<NoteDto>))]
        public async Task<ActionResult<IEnumerable<NoteDto>>> GetByUser(int idUser, [FromQuery] int currentUserId)
        {
            var query = new GetNotesByUserQuery(idUser, currentUserId);
            var notes = await _mediator.Send(query);
            return Ok(notes);
        }

        /// <summary>
        /// RÃ©cupÃ¨re toutes les notes liÃ©es Ã  un patient.
        /// </summary>
        [HttpGet("patient/{idPatient}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<NoteDto>))]
        public async Task<ActionResult<IEnumerable<NoteDto>>> GetByPatient(int idPatient, [FromQuery] int currentUserId)
        {
            var query = new GetNotesByPatientQuery(idPatient, currentUserId);
            var notes = await _mediator.Send(query);
            return Ok(notes);
        }

        /// <summary>
        /// RÃ©cupÃ¨re toutes les notes liÃ©es Ã  une consultation.
        /// </summary>
        [HttpGet("consultation/{idConsultation}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<NoteDto>))]
        public async Task<ActionResult<IEnumerable<NoteDto>>> GetByConsultation(int idConsultation, [FromQuery] int currentUserId)
        {
            var query = new GetNotesByConsultationQuery(idConsultation, currentUserId);
            var notes = await _mediator.Send(query);
            return Ok(notes);
        }

        /// <summary>
        /// RÃ©cupÃ¨re toutes les notes par type.
        /// </summary>
        [HttpGet("type/{idType}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<NoteDto>))]
        public async Task<ActionResult<IEnumerable<NoteDto>>> GetByType(int idType, [FromQuery] int currentUserId)
        {
            var query = new GetNotesByTypeQuery(idType, currentUserId);
            var notes = await _mediator.Send(query);
            return Ok(notes);
        }

        /// <summary>
        /// Met Ã  jour une note existante.
        /// </summary>
        /// <param name="id">Id de la note Ã  modifier</param>
        /// <param name="command">Commande de mise Ã  jour</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateNoteCommand command)
        {
            if (id != command.Id)
                return BadRequest("Id de la note incohÃ©rent.");

            await _mediator.Send(command);
            return Ok("Note mise Ã  jour avec succÃ¨s.");
        }

        /// <summary>
        /// Supprime une note par son Id.
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var command = new DeleteNoteCommand(id);
                await _mediator.Send(command);
                return Ok("Note supprimÃ©e avec succÃ¨s.");
            }
            catch (Exception ex) when (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)
                                    || ex.Message.Contains("introuvable", StringComparison.OrdinalIgnoreCase)
                                    || ex.Message.Contains("n'existe pas", StringComparison.OrdinalIgnoreCase))
            {
                return NotFound($"Note avec l'Id {id} introuvable.");
            }
        }
    }
}

