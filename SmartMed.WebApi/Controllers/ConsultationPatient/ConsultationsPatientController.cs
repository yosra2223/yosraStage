using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.ConsultationPatient.DTOs;
using SmartMed.Application.Metier.ConsultationPatient.Queries;
using SmartMed.Application.Metier.ConsultationPatient.Commands;

namespace SmartMed.WebApi.Controllers.ConsultationPatient
{
    [ApiController]
    [Route("api/ConsultationsPatient")]
    [ApiExplorerSettings(GroupName = "ConsultationsPatient")]
    [Tags("ConsultationsPatient")] 
    public class ConsultationsPatientController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ConsultationsPatientController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Crée une nouvelle consultation pour un patient avec un médecin.
        /// </summary>
        /// <param name="dto">Les informations de la consultation.</param>
        /// <returns>Retourne l’Id de la consultation créée.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreatePatientConsultationDto dto, CancellationToken ct)
        {
            var id = await _mediator.Send(new CreateConsultationCommand(dto), ct);
            return CreatedAtAction(nameof(GetById), new { id }, dto);
        }

        /// <summary>
        /// Retourne le contenu complet d’une consultation.
        /// </summary>
        /// <param name="id">Id de la consultation.</param>
        /// <returns>Consultation complète.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var consultation = await _mediator.Send(new GetConsultationByIdQuery(id), ct);
            return Ok(consultation);
        }

        /// <summary>
        /// Liste toutes les consultations d’un patient donné.
        /// </summary>
        /// <param name="idPatient">Id du patient.</param>
        /// <returns>Liste des consultations.</returns>
        [HttpGet("patient/{idPatient}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByPatient(int idPatient, CancellationToken ct)
        {
            var consultations = await _mediator.Send(new GetConsultationsByPatientQuery(idPatient), ct);
            return Ok(consultations);
        }

        /// <summary>
        /// Liste toutes les consultations réalisées par un médecin.
        /// </summary>
        /// <param name="idMedecin">Id du médecin.</param>
        /// <returns>Liste des consultations.</returns>
        [HttpGet("medecin/{idMedecin}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByMedecin(int idMedecin, CancellationToken ct)
        {
            var consultations = await _mediator.Send(new GetConsultationsByMedecinQuery(idMedecin), ct);
            return Ok(consultations);
        }

        /// <summary>
        /// Met à jour le motif ou la conclusion d’une consultation.
        /// </summary>
        /// <param name="id">Id de la consultation.</param>
        /// <param name="dto">Les données mises à jour.</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] ConsultationPatientDto dto, CancellationToken ct)
        {
            await _mediator.Send(new UpdateConsultationCommand(id, dto.Motif, dto.Conclusion), ct);
            return Ok(new { success = true });
        }

        /// <summary>
        /// Supprime une consultation (selon règles métier : archiver ou supprimer).
        /// </summary>
        /// <param name="id">Id de la consultation.</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _mediator.Send(new DeleteConsultationCommand(id), ct);
            return Ok(new { success = true });
        }
    }
}

