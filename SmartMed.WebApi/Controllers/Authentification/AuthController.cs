using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Authentication.DTOs;
using SmartMed.Application.Authentication.Register;
using SmartMed.Application.Authentication.Login;
using MediatR;

namespace SmartMed.WebApi.Controllers.Authentification
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiExplorerSettings(GroupName = "Authentification")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Inscription d置n nouvel utilisateur.
        /// </summary>
        /// <param name="dto">Donn馥s d段nscription</param>
        /// <returns>Identifiant de l置tilisateur cr鳬</returns>
        [HttpPost("register")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var command = new RegisterCommand
            {
                Id_Role = dto.Id_Role,
                Prefix = dto.Prefix,
                First_Name = dto.First_Name,
                Last_Name = dto.Last_Name,
                Adresse = dto.Adresse,
                Phone_Number = dto.Phone_Number,
                Email = dto.Email,
                Birth_Date = dto.Birth_Date,
                Gender = dto.Gender,
                Password = dto.Password,
                Id_Cabinet = dto.Id_Cabinet
            };

            var userId = await _mediator.Send(command);
            return Ok(new { userId });
        }

        /// <summary>
        /// Connexion d置n utilisateur existant.
        /// </summary>
        /// <param name="dto">Email et mot de passe</param>
        /// <returns>Token JWT et informations utilisateur</returns>
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([/*FromBody*/FromForm] LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new LoginCommand { Email = dto.Email, Password = dto.Password };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

    }
}
