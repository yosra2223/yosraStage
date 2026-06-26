using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.Medicaments.Commands;
using SmartMed.Application.Metier.Medicaments.Queries;

namespace SmartMed.WebApi.Controllers.Medicaments
{
    [ApiController]
    [Route("api/medicaments")]
    [ApiExplorerSettings(GroupName = "Medicaments")]
    [Tags("Medicaments")]
    public class MedicamentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MedicamentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateGeneralMedicamentCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetGeneralMedicamentByIdQuery(id));
            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet("cabinet/{idCabinet}")]
        public async Task<IActionResult> GetByCabinet(int idCabinet)
        {
            var result = await _mediator.Send(new GetMedicamentsByCabinetQuery(idCabinet));
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool includeArchived = false)
        {
            var result = await _mediator.Send(new GetAllGeneralMedicamentsQuery(includeArchived));
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateGeneralMedicamentCommand command)
        {
            command = command with { Id = id };
            var ok = await _mediator.Send(command);
            return ok ? Ok("Médicament mis à jour avec succès") : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, [FromQuery] bool archive = true)
        {
            if (archive)
            {
                var ok = await _mediator.Send(new ArchiveGeneralMedicamentCommand(id, User?.Identity?.Name));
                return ok ? Ok("Médicament archivé avec succès") : NotFound();
            }
            else
            {
                var ok = await _mediator.Send(new DeleteGeneralMedicamentCommand(id, User?.Identity?.Name));
                return ok ? Ok("Médicament supprimé définitivement") : NotFound();
            }
        }
    }

}
