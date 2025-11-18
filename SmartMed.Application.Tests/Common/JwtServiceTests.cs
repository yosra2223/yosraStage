using Xunit;
using FluentAssertions;
using SmartMed.Infrastructure.Identity.Services;
using Microsoft.Extensions.Configuration;
using SmartMed.Application.Common.Models;

namespace SmartMed.Application.Tests.Common
{
    public class JwtServiceTests
    {
        [Fact]
        public void Should_Generate_Valid_Token()
        {
            // Arrange
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "Jwt:Key", "supersecurekeywithatleast32characters!" },
                    { "Jwt:Issuer", "SmartMed" },
                    { "Jwt:Audience", "SmartMedUsers" }
                })
                .Build();

            var service = new JwtService(config);

            // Act
            var result = service.GenerateToken("123", "test@smartmed.tn", "Admin", "Dr Mohamed Grira");

            // Assert
            result.Should().NotBeNull();
            result.Token.Should().NotBeNullOrEmpty();
            result.Expiration.Should().BeAfter(DateTime.UtcNow);
        }
    }
}
