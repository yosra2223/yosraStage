using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.PatientDentaire.Commands;
using SmartMed.Application.Metier.PatientDentaire.DTOs;
using SmartMed.Application.Metier.PatientDentaire.Exceptions;
using SmartMed.Application.Metier.PatientDentaire.Queries;

namespace SmartMed.API.Controllers
{
    [ApiController]
    [Route("api/Patientsdentaire")]
    [ApiExplorerSettings(GroupName = "Patientsdentaire")]
    [Tags("Patientsdentaire")]
    public class PatientDentaireController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PatientDentaireController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Crée un nouvel acte dentaire lié à un patient, une consultation et un médecin.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<long>> Create([FromBody] CreateDentaireDto dto)
        {
            try
            {
                var id = await _mediator.Send(new CreateDentaireCommand(dto));
                return Ok(id);
            }
            catch (PatientDentaireException ex)
            {
                return StatusCode((int)ex.ErrorCode, ex.Message);
            }
        }

        /// <summary>
        /// Retourne le contenu complet d’un acte dentaire.
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DentaireDto>> GetById(int id)
        {
            try
            {
                var acte = await _mediator.Send(new GetDentaireByIdQuery(id));
                return Ok(acte);
            }
            catch (PatientDentaireException ex)
            {
                return StatusCode((int)ex.ErrorCode, ex.Message);
            }
        }

        /// <summary>
        /// Liste tous les actes dentaires réalisés pour un patient donné.
        /// </summary>
        [HttpGet("patient/{idPatient}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DentaireDto>>> GetByPatient(int idPatient)
        {
            var actes = await _mediator.Send(new GetDentairesByPatientQuery(idPatient));
            return Ok(actes);
        }

        /// <summary>
        /// Liste tous les actes dentaires liés à une consultation donnée.
        /// </summary>
        [HttpGet("consultation/{idConsultation}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DentaireDto>>> GetByConsultation(int idConsultation)
        {
            var actes = await _mediator.Send(new GetDentairesByConsultationQuery(idConsultation));
            return Ok(actes);
        }

        /// <summary>
        /// Liste tous les actes dentaires réalisés par un médecin.
        /// </summary>
        [HttpGet("medecin/{idMedecin}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DentaireDto>>> GetByMedecin(int idMedecin)
        {
            var actes = await _mediator.Send(new GetDentairesByMedecinQuery(idMedecin));
            return Ok(actes);
        }

        /// <summary>
        /// Met à jour un acte dentaire (scores cliniques, description, complications, recommandations).
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDentaireDto dto)
        {
            try
            {
                await _mediator.Send(new UpdateDentaireCommand(id, dto));
                return Ok(new { success = true });
            }
            catch (PatientDentaireException ex)
            {
                return StatusCode((int)ex.ErrorCode, ex.Message);
            }
        }

        /// <summary>
        /// Supprime (ou archive) un acte dentaire.
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _mediator.Send(new DeleteDentaireCommand(id));
                return Ok(new { success = true });
            }
            catch (PatientDentaireException ex)
            {
                return StatusCode((int)ex.ErrorCode, ex.Message);
            }
        }
    }
}

