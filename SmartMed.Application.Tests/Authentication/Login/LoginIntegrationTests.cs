using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Logging;
using SmartMed.Application.Authentication.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SmartMed.Application.Tests.Authentication.Login
{
    public class LoginIntegrationTests
    {
        private readonly HttpClient _client;

        public LoginIntegrationTests()
        {
            var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureLogging(logging =>
                    {
                        logging.AddConsole();
                        logging.SetMinimumLevel(LogLevel.Debug);
                    });
                });

            _client = factory.CreateClient();
        }


        [Fact]
        public async Task Should_Return_Token_When_Credentials_Are_Valid()
        {
            var registerDto = new RegisterDto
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

            try
            {
                var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", registerDto);
                var registerContent = await registerResponse.Content.ReadAsStringAsync();
                Console.WriteLine("?? Register Response:");
                Console.WriteLine(registerContent);

                registerResponse.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine("? Exception capturée : " + ex.Message);

                if (ex.InnerException != null)
                {
                    Console.WriteLine("?? Inner Exception : " + ex.InnerException.Message);
                }

                Console.WriteLine("?? StackTrace : " + ex.StackTrace);
                Console.WriteLine("?? Source : " + ex.Source);

                throw;
            }

            var loginDto = new
            {
                Email = "test@smartmed.tn",
                Password = "Test@123"
            };

            var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginDto);
            var loginContent = await loginResponse.Content.ReadAsStringAsync();

            Console.WriteLine("?? Login Response:");
            Console.WriteLine(loginContent);

            loginResponse.EnsureSuccessStatusCode();

            var result = JsonSerializer.Deserialize<TokenResponse>(loginContent);
            result!.Token.Should().NotBeNullOrEmpty();
        }

        private class TokenResponse
        {
            public string Token { get; set; } = string.Empty;
        }
    }
   
}
