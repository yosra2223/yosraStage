using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using SmartMed.Application.Authentication.DTOs;
using SmartMed.Application.Common.Exceptions;
using SmartMed.Application.Common.Interfaces;
using SmartMed.Domain.Entities.DataIdentity.Users;
using System.Linq;

namespace SmartMed.Application.Authentication.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponseDto>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtService _jwtService;
        private readonly IMapper _mapper;

        public LoginCommandHandler(
            UserManager<ApplicationUser> userManager,
            IJwtService jwtService,
            IMapper mapper)
        {
            _userManager = userManager;
            _jwtService = jwtService;
            _mapper = mapper;
        }

        public async Task<LoginResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email)
                       ?? throw new NotFoundException("Utilisateur introuvable");

            if (!user.Enabled)
                throw new BusinessException("Utilisateur désactivé");

            var isValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!isValid)
                throw new InvalidCredentialException("Mot de passe incorrect");

            var token = _jwtService.GenerateToken(
                     user.Id.ToString(),
                     user.Email,
                     user.Id_Role.ToString(),
                     $"{user.First_Name} {user.Last_Name}");


            var dto = _mapper.Map<LoginResponseDto>(user);
            dto.Token = token.Token;
            dto.Expiration = token.Expiration;

            return dto;
        }
    }
}
