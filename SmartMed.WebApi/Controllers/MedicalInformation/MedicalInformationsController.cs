using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.MedicalInformation.Commands;
using SmartMed.Application.Metier.MedicalInformation.Queries;

namespace SmartMed.WebApi.Controllers.MedicalInformation
{
  
        [ApiController]
        [Route("api/MedicalInformation")]
        [ApiExplorerSettings(GroupName = "MedicalInformations")]
        [Tags("MedicalInformation")]
        public class MedicalInformationsController : ControllerBase
        {
            private readonly IMediator _mediator;

            public MedicalInformationsController(IMediator mediator)
            {
                _mediator = mediator;
            }

            /// <summary>
            /// Crée une nouvelle information médicale pour un cabinet.
            /// </summary>
            /// <remarks>
            /// Exemple de requête :
            /// 
            /// POST /api/MedicalInformations
            /// {
            ///   "label": "Cardiologie",
            ///   "idCabinet": 5
            /// }
            /// </remarks>
            [HttpPost]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            public async Task<IActionResult> Create([FromBody] CreateMedicalInformationCommand command)
            {
                var result = await _mediator.Send(command);
                return Ok(result);
            }

            /// <summary>
            /// Récupère une information médicale par son identifiant unique.
            /// </summary>
            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(int id)
            {
                var result = await _mediator.Send(new GetMedicalInformationByIdQuery(id));
                if (result == null)
                    return NotFound();

                return Ok(result);
            }

            /// <summary>
            /// Récupère toutes les informations médicales d’un cabinet.
            /// </summary>
            [HttpGet("cabinet/{idCabinet}")]
            public async Task<IActionResult> GetByCabinet(int idCabinet)
            {
                var result = await _mediator.Send(new ListMedicalInformationsByCabinetQuery(idCabinet));
                return Ok(result);
            }

            /// <summary>
            /// Récupère toutes les informations médicales disponibles.
            /// </summary>
            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var result = await _mediator.Send(new ListAllMedicalInformationsQuery());
                return Ok(result);
            }

            /// <summary>
            /// Met à jour une information médicale existante.
            /// </summary>
            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, [FromBody] UpdateMedicalInformationCommand command)
            {
                // Forcer l'ID dans la Command
                command = command with { Id = id };

                await _mediator.Send(command);
                return Ok("Information médicale mise à jour avec succès");
            }

            /// <summary>
            /// Supprime ou archive une information médicale par son identifiant.
            /// </summary>
            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id, [FromQuery] bool archive = true)
            {
                await _mediator.Send(new DeleteOrArchiveMedicalInformationCommand(id, archive));
                return Ok(archive
                    ? "Information médicale archivée avec succès"
                    : "Information médicale supprimée avec succès");
            }
        }
    

}
