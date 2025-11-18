using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.Cabinets.Interfaces;
using SmartMed.Domain.Entities.DataIdentity.Users;
using SmartMed.Domain.Entities.DataMetier;

namespace SmartMed.Application.Authentication.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, string>
    {
        private readonly ICabinetService _cabinetService;

        private readonly UserManager<ApplicationUser> _userManager;
        public RegisterCommandHandler(UserManager<ApplicationUser> userManager, ICabinetService cabinetService)
        {
            _userManager = userManager;
            _cabinetService = cabinetService;
        }

        public async Task<string> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var user = new ApplicationUser
            {
                // ?? Identité
                UserName = request.Email,
                NormalizedUserName = request.Email.ToUpper(),
                Email = request.Email,
                NormalizedEmail = request.Email.ToUpper(),
                // ?? Métier
                Id_Role = request.Id_Role,
                Prefix = request.Prefix,
                First_Name = request.First_Name,
                Last_Name = request.Last_Name,
                Adresse = request.Adresse,
                PhoneNumber = request.Phone_Number,
                Birth_Date = request.Birth_Date,
                Gender = request.Gender,
                Creation_Date = DateTime.UtcNow,
                Enabled = true,
                Id_Cabinet = request.Id_Cabinet,
                // ?? Identity obligatoires
                EmailConfirmed = false,
                PhoneNumberConfirmed = false,
                TwoFactorEnabled = false,
                LockoutEnabled = false,
                AccessFailedCount = 0
            };

            if ((!request.Id_Cabinet.HasValue) || (request.Id_Cabinet <= 0))
                throw new RegistrationException("Le cabinet est obligatoire.", errorCode: 1001);

            var cabinet = await _cabinetService.GetByIdAsync(request.Id_Cabinet.Value);
            if (cabinet == null)
                throw new RegistrationException("Le cabinet spécifié n'existe pas.", errorCode: 1002);

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                throw new RegistrationException(string.Join(" | ", result.Errors.Select(e => e.Description)));

            return user.Id.ToString();
        }

    }
}
