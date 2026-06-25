using FluentAssertions;
using SmartMed.Application.Authentication.Register;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Tests.Authentication.Register
{
    public class RegisterCommandValidatorTests
    {
        [Fact]
        public void Should_Fail_When_Email_Is_Invalid()
        {
            var validator = new RegisterCommandValidator();
            var command = new RegisterCommand { Email = "invalid-email" };
            var result = validator.Validate(command);
            result.IsValid.Should().BeFalse();
        }

        [Fact]
        public void Should_Pass_When_Data_Is_Valid()
        {
            var validator = new RegisterCommandValidator();
            var command = new RegisterCommand
            {
                Email = "test@smartmed.tn",
                Password = "Test@123",
                First_Name = "Mohamed",
                Last_Name = "Grira",
                Prefix = "Dr",
                Birth_Date = DateTime.Parse("1990-05-15"),
                Id_Role = 2
            };
            var result = validator.Validate(command);
            result.IsValid.Should().BeTrue();
        }
    }

}
