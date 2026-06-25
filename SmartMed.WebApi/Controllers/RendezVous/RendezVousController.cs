using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.RendezVous.Commands;
using SmartMed.Application.Metier.RendezVous.DTOs;
using SmartMed.Application.Metier.RendezVous.Queries;

namespace SmartMed.WebApi.Controllers.RendezVous
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiExplorerSettings(GroupName = "RendezVous")]
    public class RendezVousController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RendezVousController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// CrÃ©e un nouveau rendez-vous.
        /// </summary>
        /// <returns>Retourne l'identifiant du rendez-vous crÃ©Ã©.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> Create([FromBody] CreateRendezVousCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, new { Id = id });
        }

        /// <summary>
        /// Met Ã  jour un rendez-vous existant.
        /// </summary>
        /// <param name="id">Identifiant du rendez-vous Ã  mettre Ã  jour.</param>
        /// <returns>Retourne 200 si succÃ¨s, 404 si non trouvÃ©.</returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateRendezVousCommand command)
        {
            if (id != command.Id) return BadRequest("Id mismatch");
            var success = await _mediator.Send(command);
            return success ? Ok() : NotFound();
        }

        /// <summary>
        /// Annule un rendez-vous.
        /// </summary>
        /// <param name="id">Identifiant du rendez-vous Ã  annuler.</param>
        /// <returns>Retourne 204 si succÃ¨s, 404 si non trouvÃ©.</returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Cancel(int id)
        {
            try {
                var success = await _mediator.Send(new CancelRendezVousCommand(id));
                return success ? NoContent() : NotFound();
            } catch {
                return NotFound();
            }
        }

        /// <summary>
        /// RÃ©cupÃ¨re un rendez-vous par son identifiant.
        /// </summary>
        /// <param name="id">Identifiant du rendez-vous.</param>
        /// <returns>Retourne les dÃ©tails du rendez-vous ou 404 si non trouvÃ©.</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RendezVousDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            try {
                var result = await _mediator.Send(new GetRendezVousByIdQuery(id));
                return result != null ? Ok(result) : NotFound();
            } catch {
                return NotFound();
            }
        }

        /// <summary>
        /// RÃ©cupÃ¨re tous les rendez-vous.
        /// </summary>
        /// <returns>Retourne la liste complÃ¨te des rendez-vous.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<RendezVousDto>))]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllRendezVousQuery());
            return Ok(result);
        }

        /// <summary>
        /// RÃ©cupÃ¨re les rendez-vous dâ€™un patient.
        /// </summary>
        /// <param name="idPatient">Identifiant du patient.</param>
        /// <returns>Retourne la liste des rendez-vous du patient.</returns>
        [HttpGet("patient/{idPatient:int}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<RendezVousDto>))]
        public async Task<IActionResult> GetByPatient(int idPatient)
        {
            var result = await _mediator.Send(new GetRendezVousByPatientQuery(idPatient));
            return Ok(result);
        }

        /// <summary>
        /// RÃ©cupÃ¨re les rendez-vous dâ€™un cabinet.
        /// </summary>
        /// <param name="idCabinet">Identifiant du cabinet.</param>
        /// <returns>Retourne la liste des rendez-vous du cabinet.</returns>
        [HttpGet("cabinet/{idCabinet:int}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<RendezVousDto>))]
        public async Task<IActionResult> GetByCabinet(int idCabinet)
        {
            var result = await _mediator.Send(new GetRendezVousByCabinetQuery(idCabinet));
            return Ok(result);
        }
    }
}

