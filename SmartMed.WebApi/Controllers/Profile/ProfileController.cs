using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Authentication.DTOs;
using SmartMed.Application.Authentication.Queries;
using System.Security.Claims;

namespace SmartMed.WebApi.Controllers.Profile
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiExplorerSettings(GroupName = "Profile")]
    public class ProfileController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProfileController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Récupère le profil de l’utilisateur connecté.
        /// </summary>
        /// <returns>Données du profil</returns>
        [HttpGet("me")]
        [ProducesResponseType(typeof(GeneralUserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("Identifiant utilisateur introuvable dans le token.");

            var result = await _mediator.Send(new GetGeneralUserByIdQuery { UserId = userId });
            return Ok(result);
        }
    }
}

