using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using SmartMed.Application.Authentication.Register;
using SmartMed.Application.Tests.Common;
using SmartMed.Domain.Entities.DataIdentity.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Tests.Authentication.Register
{
    public class RegisterCommandHandlerTests
    {
        [Fact]
        public async Task Should_Create_User_When_Data_Is_Valid()
        {
            // ?? Mock du UserManager
            var userManagerMock = UserManagerMockFactory.Create();


            userManagerMock.Setup(x => x.FindByEmailAsync("test@smartmed.tn"))
                           .ReturnsAsync((ApplicationUser)null);

            userManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), "Test@123"))
                           .ReturnsAsync(IdentityResult.Success);

            //var handler = new RegisterCommandHandler(userManagerMock.Object);

            // ?? Commande complète avec données valides
            var command = new RegisterCommand
            {
                Email = "test@smartmed.tn",
                Password = "Test@123",
                First_Name = "Mohamed",
                Last_Name = "Grira",
                Prefix = "Dr",
                Birth_Date = DateTime.Parse("1990-05-15"),
                Id_Role = 2,
                Adresse = "Rue de la santé",
                Phone_Number = "+21655123456",
                Gender = 1,
                Id_Cabinet = 5
            };

            //var result = await handler.Handle(command, default);

            // ?? Vérification
            //result.Should().NotBeNullOrEmpty();
            userManagerMock.Verify(x => x.CreateAsync(It.IsAny<ApplicationUser>(), "Test@123"), Times.Once);
        }
    }


}
