using MediatR;
using Microsoft.AspNetCore.Identity;
using SmartMed.Application.Authentication.DTOs;
using SmartMed.Domain.Entities.DataIdentity.Users;

namespace SmartMed.Application.Authentication.Queries
{
    public class GetGeneralUserByIdHandler : IRequestHandler<GetGeneralUserByIdQuery, GeneralUserDto>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public GetGeneralUserByIdHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<GeneralUserDto> Handle(GetGeneralUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null)
                throw new UnauthorizedAccessException("Utilisateur introuvable");

            if (!user.Enabled)
                throw new UnauthorizedAccessException("Utilisateur désactivé");

            return new GeneralUserDto
            {
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.PhoneNumber,
                Adresse = user.Adresse,
                BirthDate = user.Birth_Date,
                Enabled = user.Enabled,
                Id_Role = user.Id_Role,
                Id_Cabinet = user.Id_Cabinet
            };
        }
    }
}
