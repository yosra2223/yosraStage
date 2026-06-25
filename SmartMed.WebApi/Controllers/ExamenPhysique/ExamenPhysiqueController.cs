using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.ExamenPhysique.Commands;
using SmartMed.Application.Metier.ExamenPhysique.Queries;

namespace SmartMed.WebApi.Controllers.ExamenPhysique
{
    [ApiController]
    [Route("api/ExamenPhysique")]
    [ApiExplorerSettings(GroupName = "ExamenPhysique")]
    [Tags("ExamenPhysique")]
    public class ExamenPhysiqueController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ExamenPhysiqueController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Crée un nouvel examen physique lié à un patient, une consultation et un médecin.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateExamenPhysiqueCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(id);
        }

        /// <summary>
        /// Retourne le contenu complet d’un examen physique par son identifiant.
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetExamenPhysiqueByIdQuery(id));
            return Ok(result);
        }

        /// <summary>
        /// Liste tous les examens physiques réalisés pour un patient donné.
        /// </summary>
        [HttpGet("patient/{idPatient}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByPatient(int idPatient)
        {
            var result = await _mediator.Send(new GetExamenPhysiqueByPatientQuery(idPatient));
            return Ok(result);
        }

        /// <summary>
        /// Liste tous les examens physiques liés à une consultation donnée.
        /// </summary>
        [HttpGet("consultation/{idConsultation}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByConsultation(int idConsultation)
        {
            var result = await _mediator.Send(new GetExamenPhysiqueByConsultationQuery(idConsultation));
            return Ok(result);
        }

        /// <summary>
        /// Liste tous les examens physiques réalisés par un médecin donné.
        /// </summary>
        [HttpGet("medecin/{idMedecin}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByMedecin(int idMedecin)
        {
            var result = await _mediator.Send(new GetExamenPhysiqueByMedecinQuery(idMedecin));
            return Ok(result);
        }

        /// <summary>
        /// Met à jour les observations, le score de gravité ou les commentaires d’un examen physique.
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateExamenPhysiqueCommand command)
        {
            if (id != command.Id) return BadRequest("L'Id dans l'URL ne correspond pas à l'Id du corps.");
            await _mediator.Send(command);
            return Ok();
        }

        /// <summary>
        /// Supprime un examen physique (selon règles métier : archiver ou supprimer).
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteExamenPhysiqueCommand(id));
            return Ok();
        }
    }
}

