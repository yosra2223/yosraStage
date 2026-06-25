using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.Ordonnances.Commands;
using SmartMed.Application.Metier.Ordonnances.DTOs;
using SmartMed.Application.Metier.Ordonnances.Queries;

namespace SmartMed.WebApi.Controllers.Ordonnances
{
    [ApiController]
    [Route("api/Ordonnances")]
    [Produces("application/json")]
    [ApiExplorerSettings(GroupName = "Ordonnances")]
    [Tags("Ordonnances")]

    public class OrdonnancesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<OrdonnancesController> _logger;

        public OrdonnancesController(IMediator mediator, ILogger<OrdonnancesController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <summary>
        /// Crée une nouvelle ordonnance pour un patient par un médecin.
        /// </summary>
        /// <param name="dto">Les données de l’ordonnance.</param>
        /// <param name="ct">Token d’annulation.</param>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] OrdonnanceDto dto, CancellationToken ct)
        {
            var id = await _mediator.Send(new CreateOrdonnanceCommand(dto), ct);
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        /// <summary>
        /// Retourne le contenu complet d’une ordonnance par son Id.
        /// </summary>
        /// <param name="id">Identifiant de l’ordonnance.</param>
        /// <param name="ct">Token d’annulation.</param>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<OrdonnanceDto>> GetById(int id, CancellationToken ct)
        {
            var ordonnance = await _mediator.Send(new GetOrdonnanceByIdQuery(id), ct);
            if (ordonnance == null) return NotFound();
            return Ok(ordonnance);
        }

        /// <summary>
        /// Liste toutes les ordonnances d’un patient donné.
        /// </summary>
        /// <param name="idPatient">Identifiant du patient.</param>
        /// <param name="ct">Token d’annulation.</param>
        [HttpGet("patient/{idPatient}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<List<OrdonnanceDto>>> GetByPatient(int idPatient, CancellationToken ct)
        {
            var ordonnances = await _mediator.Send(new GetOrdonnancesByPatientQuery(idPatient), ct);
            return Ok(ordonnances);
        }

        /// <summary>
        /// Liste toutes les ordonnances créées par un médecin.
        /// </summary>
        /// <param name="idMedecin">Identifiant du médecin.</param>
        /// <param name="ct">Token d’annulation.</param>
        [HttpGet("medecin/{idMedecin}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<List<OrdonnanceDto>>> GetByMedecin(int idMedecin, CancellationToken ct)
        {
            var ordonnances = await _mediator.Send(new GetOrdonnancesByMedecinQuery(idMedecin), ct);
            return Ok(ordonnances);
        }

        /// <summary>
        /// Met à jour le commentaire, le document ou la portabilité d’une ordonnance.
        /// </summary>
        /// <param name="id">Identifiant de l’ordonnance.</param>
        /// <param name="dto">Les données mises à jour.</param>
        /// <param name="ct">Token d’annulation.</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(int id, [FromBody] OrdonnanceDto dto, CancellationToken ct)
        {
            await _mediator.Send(new UpdateOrdonnanceCommand(id, dto), ct);
            return Ok(new { success = true });
        }

        /// <summary>
        /// Supprime une ordonnance (archivage ou suppression définitive selon règles métier).
        /// </summary>
        /// <param name="id">Identifiant de l’ordonnance.</param>
        /// <param name="ct">Token d’annulation.</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _mediator.Send(new DeleteOrdonnanceCommand(id), ct);
            return Ok(new { success = true });
        }
    }
}

