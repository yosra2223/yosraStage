using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.ConfigCabinetTraitmentType.Commands;
using SmartMed.Application.Metier.ConfigCabinetTraitmentType.Queries;
using SmartMed.Application.Metier.ConfigCabinetTraitmentTypes.Commands;
using SmartMed.Application.Metier.ConfigCabinetTraitmentTypes.DTOs;

namespace SmartMed.WebApi.Controllers.TraitmentType
{
    [ApiController]
    [Route("api/services")]
    [ApiExplorerSettings(GroupName = "TraitmentTypes")]
    [Tags("TraitmentTypes")]
    public class TraitmentTypeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TraitmentTypeController(IMediator mediator)
            => _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TraitmentTypeDto dto)
        {
            var id = await _mediator.Send(new CreateTraitmentTypeCommand
            {
                Label = dto.Label,
                DefaultPrice = dto.DefaultPrice,
                Description = dto.Description,
                IdCabinet = dto.IdCabinet
            });

            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _mediator.Send(new GetTraitmentTypeByIdQuery(id)));

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _mediator.Send(new GetAllTraitmentTypesQuery()));

        [HttpGet("cabinet/{idCabinet}")]
        public async Task<IActionResult> GetByCabinet(int idCabinet)
            => Ok(await _mediator.Send(
                new GetTraitmentTypesByCabinetQuery(idCabinet)));

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TraitmentTypeDto dto)
        {
            var success = await _mediator.Send(new UpdateTraitmentTypeCommand
            {
                Id = id,
                Label = dto.Label,
                DefaultPrice = dto.DefaultPrice,
                Description = dto.Description,
                IdCabinet = dto.IdCabinet
            });

            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _mediator.Send(new DeleteTraitmentTypeCommand { Id = id });
            return success ? NoContent() : NotFound();
        }
    }

}
