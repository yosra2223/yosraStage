using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.OrdonnanceMedicament.Commands;
using SmartMed.Application.Metier.OrdonnanceMedicament.DTOs;
using SmartMed.Application.Metier.OrdonnanceMedicament.Queries;

namespace SmartMed.WebApi.Controllers.Ordonnances
{
    [ApiController]
    [Route("api/ordonnancemedicament")]
    [ApiExplorerSettings(GroupName = "OrdonnanceMedicament")]
    [Tags("OrdonnanceMedicament")]
    public class OrdonnanceMedicamentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdonnanceMedicamentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Ajoute un médicament à une ordonnance existante.
        /// </summary>
        [HttpPost("{idOrdonnance}/medicaments")]
        [ProducesResponseType(typeof(MedicamentResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddMedicament(int idOrdonnance, [FromBody] CreateMedicamentDto dto)
        {
            var result = await _mediator.Send(new AddMedicamentCommand(idOrdonnance, dto));
            return Ok(result);
        }

        /// <summary>
        /// Retourne le détail d’un médicament prescrit.
        /// </summary>
        [HttpGet("medicaments/{id}")]
        [ProducesResponseType(typeof(MedicamentResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMedicamentById(int id)
        {
            var result = await _mediator.Send(new GetMedicamentByIdQuery(id));
            if (result == null) return NotFound();
            return Ok(result);
        }

        /// <summary>
        /// Liste tous les médicaments associés à une ordonnance.
        /// </summary>
        [HttpGet("{idOrdonnance}/medicaments")]
        [ProducesResponseType(typeof(IEnumerable<MedicamentResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMedicamentsByOrdonnance(int idOrdonnance)
        {
            var result = await _mediator.Send(new GetMedicamentsByOrdonnanceQuery(idOrdonnance));
            return Ok(result);
        }

        /// <summary>
        /// Met à jour un médicament d’une ordonnance.
        /// </summary>
        [HttpPut("medicaments/{id}")]
        [ProducesResponseType(typeof(MedicamentResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateMedicament(int id, [FromBody] UpdateMedicamentDto dto)
        {
            var result = await _mediator.Send(new UpdateMedicamentCommand(id, dto));
            if (result == null) return NotFound();
            return Ok(result);
        }

        /// <summary>
        /// Supprime un médicament d’une ordonnance.
        /// </summary>
        [HttpDelete("medicaments/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteMedicament(int id)
        {
            var success = await _mediator.Send(new DeleteMedicamentCommand(id));
            if (!success) return NotFound();
            return Ok(new { success = true });
        }
    }
}

