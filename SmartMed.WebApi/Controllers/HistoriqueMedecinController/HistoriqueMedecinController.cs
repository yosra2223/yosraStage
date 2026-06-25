using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Commands;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.DTOs;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Queries;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartMed.API.Controllers
{
    /// <summary>
    /// API pour gérer l’historique des relations patient-médecin.
    /// Permet de créer, consulter, modifier et supprimer les historiques.
    /// </summary>
    [ApiController]
    [Route("api/patient-historique-medical")]
    [ApiExplorerSettings(GroupName = "PatientHistoriqueMedical")]
    [Tags("Patient Historique Médicale")]
    public class HistoriqueMedecinController : ControllerBase
    {
        private readonly IMediator _mediator;

        public HistoriqueMedecinController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Crée un nouvel historique patient-médecin.
        /// </summary>
        /// <param name="command">Commande contenant les infos patient, médecin et période.</param>
        /// <returns>Id de l’historique créé.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateHistoriqueCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        /// <summary>
        /// Récupère un historique par son Id.
        /// </summary>
        /// <param name="id">Identifiant de l’historique.</param>
        /// <returns>Détails de l’historique.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(HistoriqueDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var historique = await _mediator.Send(new GetHistoriqueByIdQuery(id));
            return historique is null ? NotFound() : Ok(historique);
        }

        /// <summary>
        /// Liste tous les historiques d’un patient.
        /// </summary>
        /// <param name="idPatient">Identifiant du patient.</param>
        /// <returns>Liste des historiques du patient.</returns>
        [HttpGet("patient/{idPatient}")]
        [ProducesResponseType(typeof(IEnumerable<HistoriqueDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByPatient(int idPatient)
        {
            var historiques = await _mediator.Send(new GetHistoriquesByPatientQuery(idPatient));
            return Ok(historiques);
        }

        /// <summary>
        /// Liste tous les patients suivis par un médecin.
        /// </summary>
        /// <param name="idMedecin">Identifiant du médecin.</param>
        /// <returns>Liste des patients suivis par ce médecin.</returns>
        [HttpGet("medecin/{idMedecin}")]
        [ProducesResponseType(typeof(IEnumerable<HistoriqueDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByMedecin(int idMedecin)
        {
            var historiques = await _mediator.Send(new GetHistoriquesByMedecinQuery(idMedecin));
            return Ok(historiques);
        }

        /// <summary>
        /// Met à jour un historique patient-médecin.
        /// </summary>
        /// <param name="id">Identifiant de l’historique.</param>
        /// <param name="command">Commande contenant les nouvelles données.</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateHistoriqueCommand command)
        {
            if (id != command.Id) return BadRequest("Id mismatch.");
            await _mediator.Send(command);
            return NoContent();
        }

        /// <summary>
        /// Supprime un historique patient-médecin.
        /// </summary>
        /// <param name="id">Identifiant de l’historique.</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteHistoriqueCommand(id));
            return NoContent();
        }


    }
}
