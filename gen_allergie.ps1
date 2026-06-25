$ErrorActionPreference = "Stop"

$appMetierPath = "c:\Users\MOHAMED AMINE\Desktop\projet asteel\SmartMedIA\SmartMed.Application\Metier\PatientAllergie"
New-Item -ItemType Directory -Force -Path "$appMetierPath\Commands"
New-Item -ItemType Directory -Force -Path "$appMetierPath\DTOs"
New-Item -ItemType Directory -Force -Path "$appMetierPath\Exceptions"
New-Item -ItemType Directory -Force -Path "$appMetierPath\Handlers"
New-Item -ItemType Directory -Force -Path "$appMetierPath\Interfaces"
New-Item -ItemType Directory -Force -Path "$appMetierPath\Queries"
New-Item -ItemType Directory -Force -Path "$appMetierPath\Validators"

$infraServicePath = "c:\Users\MOHAMED AMINE\Desktop\projet asteel\SmartMedIA\SmartMed.Infrastructure\Persistance\Services"
$webApiControllerPath = "c:\Users\MOHAMED AMINE\Desktop\projet asteel\SmartMedIA\SmartMed.WebApi\Controllers\PatientAllergie"
New-Item -ItemType Directory -Force -Path $webApiControllerPath

# 1. DTOs
@"
using System;
namespace SmartMed.Application.Metier.PatientAllergie.DTOs
{
    public class CreatePatientAllergieDto {
        public int IdPatient { get; set; }
        public string NomPatient { get; set; }
        public string TypeAllergie { get; set; }
        public string Substance { get; set; }
        public string Reaction { get; set; }
        public string Gravite { get; set; }
    }
    public class UpdatePatientAllergieDto {
        public string NomPatient { get; set; }
        public string TypeAllergie { get; set; }
        public string Substance { get; set; }
        public string Reaction { get; set; }
        public string Gravite { get; set; }
    }
    public class PatientAllergieDto {
        public int Id { get; set; }
        public int IdPatient { get; set; }
        public string NomPatient { get; set; }
        public string TypeAllergie { get; set; }
        public string Substance { get; set; }
        public string Reaction { get; set; }
        public string Gravite { get; set; }
    }
}
"@ | Out-File -FilePath "$appMetierPath\DTOs\PatientAllergieDtos.cs" -Encoding utf8

# 2. Exceptions
@"
using System;
namespace SmartMed.Application.Metier.PatientAllergie.Exceptions
{
    public class PatientAllergieException : Exception
    {
        public int ErrorCode { get; }
        public PatientAllergieException(int errorCode, string message) : base(message) { ErrorCode = errorCode; }
    }
}
"@ | Out-File -FilePath "$appMetierPath\Exceptions\PatientAllergieException.cs" -Encoding utf8

# 3. Interfaces
@"
using SmartMed.Domain.Entities.DataMetier;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Interfaces
{
    public interface IPatientAllergieService
    {
        Task<long> CreateAsync(GeneralPatientAllergie allergie);
        Task<GeneralPatientAllergie> GetByIdAsync(int id);
        Task<IEnumerable<GeneralPatientAllergie>> GetByPatientAsync(int idPatient);
        Task UpdateAsync(GeneralPatientAllergie allergie);
        Task DeleteAsync(int id);
    }
}
"@ | Out-File -FilePath "$appMetierPath\Interfaces\IPatientAllergieService.cs" -Encoding utf8

# 4. Commands/Queries
@"
using MediatR;
using SmartMed.Application.Metier.PatientAllergie.DTOs;
using System.Collections.Generic;

namespace SmartMed.Application.Metier.PatientAllergie.Commands
{
    public record CreatePatientAllergieCommand(CreatePatientAllergieDto Dto) : IRequest<long>;
    public record UpdatePatientAllergieCommand(int Id, UpdatePatientAllergieDto Dto) : IRequest;
    public record DeletePatientAllergieCommand(int Id) : IRequest;
}

namespace SmartMed.Application.Metier.PatientAllergie.Queries
{
    public record GetPatientAllergieByIdQuery(int Id) : IRequest<PatientAllergieDto>;
    public record GetPatientAllergiesByPatientQuery(int IdPatient) : IRequest<IEnumerable<PatientAllergieDto>>;
}
"@ | Out-File -FilePath "$appMetierPath\Commands\CommandsQueries.cs" -Encoding utf8

# 5. Handlers
@"
using MediatR;
using SmartMed.Application.Metier.PatientAllergie.Commands;
using SmartMed.Application.Metier.PatientAllergie.Queries;
using SmartMed.Application.Metier.PatientAllergie.DTOs;
using SmartMed.Application.Metier.PatientAllergie.Interfaces;
using SmartMed.Application.Metier.PatientAllergie.Exceptions;
using SmartMed.Domain.Entities.DataMetier;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Handlers
{
    public class PatientAllergieHandlers : 
        IRequestHandler<CreatePatientAllergieCommand, long>,
        IRequestHandler<UpdatePatientAllergieCommand>,
        IRequestHandler<DeletePatientAllergieCommand>,
        IRequestHandler<GetPatientAllergieByIdQuery, PatientAllergieDto>,
        IRequestHandler<GetPatientAllergiesByPatientQuery, IEnumerable<PatientAllergieDto>>
    {
        private readonly IPatientAllergieService _service;

        public PatientAllergieHandlers(IPatientAllergieService service) => _service = service;

        public async Task<long> Handle(CreatePatientAllergieCommand request, CancellationToken cancellationToken)
        {
            var allergie = new GeneralPatientAllergie {
                IdPatient = request.Dto.IdPatient,
                NomPatient = request.Dto.NomPatient,
                TypeAllergie = request.Dto.TypeAllergie,
                Substance = request.Dto.Substance,
                Reaction = request.Dto.Reaction,
                Gravite = request.Dto.Gravite
            };
            return await _service.CreateAsync(allergie);
        }

        public async Task Handle(UpdatePatientAllergieCommand request, CancellationToken cancellationToken)
        {
            var existing = await _service.GetByIdAsync(request.Id);
            if (existing == null) throw new PatientAllergieException(404, "Allergie introuvable");

            existing.NomPatient = request.Dto.NomPatient;
            existing.TypeAllergie = request.Dto.TypeAllergie;
            existing.Substance = request.Dto.Substance;
            existing.Reaction = request.Dto.Reaction;
            existing.Gravite = request.Dto.Gravite;

            await _service.UpdateAsync(existing);
        }

        public async Task Handle(DeletePatientAllergieCommand request, CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(request.Id);
        }

        public async Task<PatientAllergieDto> Handle(GetPatientAllergieByIdQuery request, CancellationToken cancellationToken)
        {
            var existing = await _service.GetByIdAsync(request.Id);
            if (existing == null) throw new PatientAllergieException(404, "Allergie introuvable");
            
            return new PatientAllergieDto {
                Id = existing.Id,
                IdPatient = existing.IdPatient,
                NomPatient = existing.NomPatient,
                TypeAllergie = existing.TypeAllergie,
                Substance = existing.Substance,
                Reaction = existing.Reaction,
                Gravite = existing.Gravite
            };
        }

        public async Task<IEnumerable<PatientAllergieDto>> Handle(GetPatientAllergiesByPatientQuery request, CancellationToken cancellationToken)
        {
            var allergies = await _service.GetByPatientAsync(request.IdPatient);
            return allergies.Select(a => new PatientAllergieDto {
                Id = a.Id,
                IdPatient = a.IdPatient,
                NomPatient = a.NomPatient,
                TypeAllergie = a.TypeAllergie,
                Substance = a.Substance,
                Reaction = a.Reaction,
                Gravite = a.Gravite
            }).ToList();
        }
    }
}
"@ | Out-File -FilePath "$appMetierPath\Handlers\PatientAllergieHandlers.cs" -Encoding utf8

# 6. Validators
@"
using FluentValidation;
using SmartMed.Application.Metier.PatientAllergie.Commands;

namespace SmartMed.Application.Metier.PatientAllergie.Validators
{
    public class CreatePatientAllergieCommandValidator : AbstractValidator<CreatePatientAllergieCommand>
    {
        public CreatePatientAllergieCommandValidator()
        {
            RuleFor(x => x.Dto.IdPatient).GreaterThan(0);
            RuleFor(x => x.Dto.TypeAllergie).NotEmpty();
            RuleFor(x => x.Dto.Substance).NotEmpty();
        }
    }
}
"@ | Out-File -FilePath "$appMetierPath\Validators\Validators.cs" -Encoding utf8

# 7. Service (Infrastructure)
@"
using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.PatientAllergie.Interfaces;
using SmartMed.Application.Metier.PatientAllergie.Exceptions;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class PatientAllergieService : IPatientAllergieService
    {
        private readonly SmartMedDbContext _context;

        public PatientAllergieService(SmartMedDbContext context)
        {
            _context = context;
        }

        public async Task<long> CreateAsync(GeneralPatientAllergie allergie)
        {
            _context.GeneralPatientAllergies.Add(allergie);
            await _context.SaveChangesAsync();
            return allergie.Id;
        }

        public async Task<GeneralPatientAllergie> GetByIdAsync(int id)
        {
            return await _context.GeneralPatientAllergies.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<GeneralPatientAllergie>> GetByPatientAsync(int idPatient)
        {
            return await _context.GeneralPatientAllergies.Where(x => x.IdPatient == idPatient).ToListAsync();
        }

        public async Task UpdateAsync(GeneralPatientAllergie allergie)
        {
            _context.GeneralPatientAllergies.Update(allergie);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.GeneralPatientAllergies.FindAsync(id);
            if (entity != null)
            {
                _context.GeneralPatientAllergies.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
"@ | Out-File -FilePath "$infraServicePath\PatientAllergieService.cs" -Encoding utf8


# 8. Controller (WebApi)
@"
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.PatientAllergie.Commands;
using SmartMed.Application.Metier.PatientAllergie.DTOs;
using SmartMed.Application.Metier.PatientAllergie.Exceptions;
using SmartMed.Application.Metier.PatientAllergie.Queries;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartMed.API.Controllers
{
    [ApiController]
    [Route("api/patientallergie")]
    [ApiExplorerSettings(GroupName = "PatientAllergie")]
    [Tags("PatientAllergie")]
    public class PatientAllergieController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PatientAllergieController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<long>> Create([FromBody] CreatePatientAllergieDto dto)
        {
            try { return Ok(await _mediator.Send(new CreatePatientAllergieCommand(dto))); }
            catch (PatientAllergieException ex) { return StatusCode(ex.ErrorCode, ex.Message); }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientAllergieDto>> GetById(int id)
        {
            try { return Ok(await _mediator.Send(new GetPatientAllergieByIdQuery(id))); }
            catch (PatientAllergieException ex) { return StatusCode(ex.ErrorCode, ex.Message); }
        }

        [HttpGet("patient/{idPatient}")]
        public async Task<ActionResult<IEnumerable<PatientAllergieDto>>> GetByPatient(int idPatient)
        {
            return Ok(await _mediator.Send(new GetPatientAllergiesByPatientQuery(idPatient)));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePatientAllergieDto dto)
        {
            try { await _mediator.Send(new UpdatePatientAllergieCommand(id, dto)); return Ok(); }
            catch (PatientAllergieException ex) { return StatusCode(ex.ErrorCode, ex.Message); }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try { await _mediator.Send(new DeletePatientAllergieCommand(id)); return Ok(); }
            catch (PatientAllergieException ex) { return StatusCode(ex.ErrorCode, ex.Message); }
        }
    }
}
"@ | Out-File -FilePath "$webApiControllerPath\PatientAllergieController.cs" -Encoding utf8

Write-Host "Code generation completed successfully."
