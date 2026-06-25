using MediatR;
using SmartMed.Application.Authentication.DTOs;
using System.ComponentModel.DataAnnotations;

namespace SmartMed.Application.Authentication.Login
{
    public class LoginCommand : IRequest<LoginResponseDto>
    {
        [Required]
        public string? Email { get; set; }

        [Required]
        public string? Password { get; set; }
    }
}
