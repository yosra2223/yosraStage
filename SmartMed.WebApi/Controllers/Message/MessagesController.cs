using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.GeneralPatientReferral.Commands;
using SmartMed.Application.Metier.GeneralPatientReferral.DTOs;
using SmartMed.Application.Metier.GeneralPatientReferral.Queries;

namespace SmartMed.WebApi.Controllers.Referral
{
    [ApiController]
    [Route("api/referrals")]
    [ApiExplorerSettings(GroupName = "patient-referral")]
    [Tags("patient-referral")]
    public class ReferralController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReferralController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Crée une nouvelle référence médicale (lettre d’orientation).
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateReferral([FromBody] ReferralDto referral)
        {
            var command = new CreateReferralCommand();
            var id = await _mediator.Send(command);

            return CreatedAtAction(
                nameof(GetReferralById),
                new { id },
                id
            );
        }

        /// <summary>
        /// Récupère une référence médicale par son identifiant.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetReferralById(int id)
        {
            var result = await _mediator.Send(new GetReferralByIdQuery(id));
            if (result == null) return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Liste toutes les références médicales d’un patient.
        /// </summary>
        [HttpGet("patient/{idPatient:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetByPatient(int idPatient)
        {
            var result = await _mediator.Send(
                new GetReferralsByPatientQuery(idPatient)
            );

            return Ok(result);
        }

        /// <summary>
        /// Liste toutes les références envoyées par un médecin source.
        /// </summary>
        [HttpGet("source/{idMedecinSource:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBySource(int idMedecinSource)
        {
            var result = await _mediator.Send(
                new GetReferralsBySourceQuery(idMedecinSource)
            );

            return Ok(result);
        }

        /// <summary>
        /// Liste toutes les références reçues par un médecin cible.
        /// </summary>
        [HttpGet("cible/{idMedecinCible:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByCible(int idMedecinCible)
        {
            var result = await _mediator.Send(
                new GetReferralsByCibleQuery(idMedecinCible)
            );

            return Ok(result);
        }

        /// <summary>
        /// Met à jour une référence médicale existante.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateReferral(int id, [FromBody] ReferralDto referral)
        {
            await _mediator.Send(new UpdateReferralCommand(id, referral));
            return NoContent();
        }

        /// <summary>
        /// Supprime une référence médicale (suppression ou archivage selon règles métier).
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteReferral(int id)
        {
            await _mediator.Send(new DeleteReferralCommand(id));
            return NoContent();
        }
    }
}
