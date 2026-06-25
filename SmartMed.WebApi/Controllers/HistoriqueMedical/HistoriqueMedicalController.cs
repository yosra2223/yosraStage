using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.HistoriqueMedical.Commands;
using SmartMed.Application.Metier.HistoriqueMedical.Commands.SmartMed.Application.Metier.HistoriqueMedical.Commands;
using SmartMed.Application.Metier.HistoriqueMedical.DTOs;
using SmartMed.Application.Metier.HistoriqueMedical.Queries;
using SmartMed.Domain.Entities.DataMetier;

namespace SmartMed.API.Controllers.Metier
{
    [ApiController]
    [Route("api/historique-medical")]
    [ApiExplorerSettings(GroupName = "HistoriqueMedical")]
    public class HistoriqueMedicalController : ControllerBase
    {
        private readonly IMediator _mediator;

        public HistoriqueMedicalController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Crée un nouvel historique médical.
        /// </summary>
        /// <remarks>Retourne l'identifiant de l'historique créé. Vérifie la validité du patient, médecin et consultation.</remarks>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateHistoriqueCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(id);
        }

        /// <summary>
        /// Met à jour un historique médical existant.
        /// </summary>
        /// <param name="id">Identifiant de l'historique à mettre à jour</param>
        /// <param name="dto">Données de mise à jour</param>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateHistoriqueMedicalDto dto)
        {
            var command = new UpdateHistoriqueCommand
            {
                Id = id,
                Dto = dto
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// Supprime un historique médical.
        /// </summary>
        /// <param name="id">Identifiant de l'historique à supprimer</param>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteHistoriqueCommand { Id = id });
            return Ok();
        }

        /// <summary>
        /// Récupère un historique médical par son identifiant.
        /// </summary>
        /// <param name="id">Identifiant de l'historique</param>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GeneralPatientHistoriqueMedical>> GetById(int id)
        {
            var result = await _mediator.Send(new GetHistoriqueByIdQuery { Id = id });
            return Ok(result);
        }

        /// <summary>
        /// Liste tous les historiques d'un patient.
        /// </summary>
        /// <param name="patientId">Identifiant du patient</param>
        [HttpGet("patient/{patientId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<GeneralPatientHistoriqueMedical>>> GetByPatient(int patientId)
        {
            var result = await _mediator.Send(new GetHistoriquesByPatientQuery { IdPatient = patientId });
            return Ok(result);
        }

        /// <summary>
        /// Liste tous les historiques liés à une consultation.
        /// </summary>
        /// <param name="consultationId">Identifiant de la consultation</param>
        [HttpGet("consultation/{consultationId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<GeneralPatientHistoriqueMedical>>> GetByConsultation(int consultationId)
        {
            var result = await _mediator.Send(new GetHistoriquesByConsultationQuery { IdConsultation = consultationId });
            return Ok(result);
        }
    }
}
