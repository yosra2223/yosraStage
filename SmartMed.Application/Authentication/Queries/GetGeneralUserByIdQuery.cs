using MediatR;
using SmartMed.Application.Authentication.DTOs;

namespace SmartMed.Application.Authentication.Queries
{
    public class GetGeneralUserByIdQuery : IRequest<GeneralUserDto>
    {
        public string? UserId { get; set; }
    }
}
