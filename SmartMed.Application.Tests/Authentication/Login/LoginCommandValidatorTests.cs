using FluentAssertions;
using SmartMed.Application.Authentication.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Tests.Authentication.Login
{
    public class LoginCommandValidatorTests
    {
        [Fact]
        public void Should_Fail_When_Password_Is_Empty()
        {
            var validator = new LoginCommandValidator();
            var command = new LoginCommand { Email = "test@smartmed.tn", Password = "" };
            var result = validator.Validate(command);
            result.IsValid.Should().BeFalse();
        }

        [Fact]
        public void Should_Pass_When_Data_Is_Valid()
        {
            var validator = new LoginCommandValidator();
            var command = new LoginCommand { Email = "test@smartmed.tn", Password = "Test@123" };
            var result = validator.Validate(command);
            result.IsValid.Should().BeTrue();
        }
    }

}
