using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using SmartMed.Application.Authentication.DTOs;
using SmartMed.Application.Authentication.Login;
using SmartMed.Application.Common.Interfaces;
using SmartMed.Application.Common.Models;
using SmartMed.Application.Tests.Common;
using SmartMed.Domain.Entities;
using SmartMed.Domain.Entities.DataIdentity.Role;
using SmartMed.Domain.Entities.DataIdentity.Users;
using System.Threading.Tasks;
using Xunit;

namespace SmartMed.Application.Tests.Authentication.Login
{
    public class LoginCommandHandlerTests
    {
        [Fact]
        public async Task Should_Return_Token_When_Credentials_Are_Valid()
        {
            var userManagerMock = UserManagerMockFactory.Create();           

            var user = new ApplicationUser
            {
                Id = 1,
                Email = "test@smartmed.tn",
                First_Name = "Test",
                Last_Name = "User",
                Enabled = true,
                Role = new ApplicationRole { Name = "Admin" }
            };

            userManagerMock.Setup(x => x.FindByEmailAsync("test@smartmed.tn"))
                .ReturnsAsync(user);

            userManagerMock.Setup(x => x.CheckPasswordAsync(user, "Test@123"))
                .ReturnsAsync(true);

            var jwtServiceMock = new Mock<IJwtService>();
            jwtServiceMock.Setup(x => x.GenerateToken(
                user.Id.ToString(),
                user.Email,
                user.Role.Name,
                $"{user.First_Name} {user.Last_Name}"))
                .Returns(new JwtTokenResult
                {
                    Token = "fake-jwt-token",
                    Expiration = System.DateTime.UtcNow.AddHours(2)
                });

            var mapperMock = new Mock<IMapper>();
            mapperMock.Setup(x => x.Map<LoginResponseDto>(user))
                .Returns(new LoginResponseDto
                {
                    FullName = $"{user.First_Name} {user.Last_Name}",
                    Role = user.Role.Name
                });

            var handler = new LoginCommandHandler(
                userManagerMock.Object,
                jwtServiceMock.Object,
                mapperMock.Object);

            var command = new LoginCommand { Email = "test@smartmed.tn", Password = "Test@123" };

            // Act
            var result = await handler.Handle(command, default);

            // Assert
            result.Should().NotBeNull();
            result.Token.Should().Be("fake-jwt-token");
            result.FullName.Should().Be("Test User");
            result.Role.Should().Be("Admin");
        }
      
    }
}
