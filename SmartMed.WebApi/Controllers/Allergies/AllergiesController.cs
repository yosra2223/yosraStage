using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.Allergies.Commands;
using SmartMed.Application.Metier.Allergies.Queries;

namespace SmartMed.WebApi.Controllers.Allergies
{
   
        [ApiController]
        [Route("api/AllergiesGlobales")]
        [ApiExplorerSettings(GroupName = "AllergiesGlobales")]
        [Tags("AllergiesGlobales")]
        public class AllergiesGlobalesController : ControllerBase
        {
            private readonly IMediator _mediator;

            public AllergiesGlobalesController(IMediator mediator)
            {
                _mediator = mediator;
            }

            /// <summary>
            /// Crée une nouvelle allergie globale dans le dictionnaire.
            /// </summary>
            /// <remarks>
            /// Exemple de requête :
            /// 
            /// POST /api/AllergiesGlobales
            /// {
            ///   "allergy": "Pénicilline",
            ///   "description": "Réaction cutanée sévère"
            /// }
            /// </remarks>
            [HttpPost]
            [ProducesResponseType(StatusCodes.Status201Created)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            public async Task<IActionResult> Create([FromBody] CreateGeneralAllergyCommand command)
            {
                var id = await _mediator.Send(command);
                return CreatedAtAction(nameof(GetById), new { id }, id);
            }

            /// <summary>
            /// Récupère une allergie globale par son identifiant unique.
            /// </summary>
            [HttpGet("{id}")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            public async Task<IActionResult> GetById(int id)
            {
                var result = await _mediator.Send(new GetGeneralAllergyByIdQuery(id));
                if (result == null)
                    return NotFound();

                return Ok(result);
            }

            /// <summary>
            /// Liste toutes les allergies globales disponibles.
            /// </summary>
            [HttpGet]
            [ProducesResponseType(StatusCodes.Status200OK)]
            public async Task<IActionResult> GetAll([FromQuery] bool includeArchived = false)
            {
                var result = await _mediator.Send(new GetAllGeneralAllergiesQuery(includeArchived));
                return Ok(result);
            }

            /// <summary>
            /// Met à jour une allergie globale existante.
            /// </summary>
            [HttpPut("{id}")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            public async Task<IActionResult> Update(int id, [FromBody] UpdateGeneralAllergyCommand command)
            {
                // Forcer l'ID dans la Command
                command = command with { Id = id };

                var ok = await _mediator.Send(command);
                return ok ? Ok("Allergie mise à jour avec succès") : NotFound();
            }

            /// <summary>
            /// Supprime ou archive une allergie globale.
            /// </summary>
            [HttpDelete("{id}")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            public async Task<IActionResult> Delete(int id, [FromQuery] bool archive = true)
            {
                if (archive)
                {
                    var ok = await _mediator.Send(new ArchiveGeneralAllergyCommand(id, User?.Identity?.Name));
                    return ok ? Ok("Allergie archivée avec succès") : NotFound();
                }
                else
                {
                    // Suppression définitive (si tu veux l’implémenter)
                    // Ici tu pourrais envoyer une DeleteGeneralAllergyCommand
                    return BadRequest("Suppression définitive non implémentée, utilisez archive=true.");
                }
            }
        }
    

}
