using FluentAssertions;
using Moq;
using SmartMed.Application.Metier.Consultations.Commands;
using SmartMed.Application.Metier.Consultations.Handlers;
using SmartMed.Application.Metier.Consultations.Interfaces;
using Xunit;

namespace SmartMed.Application.Tests.Consultation.Handlers
{
    public class CreateConsultationCommandHandlerTests
    {
        private readonly Mock<IConsultationService> _mockService;
        private readonly CreateConsultationCommandHandler _handler;

        public CreateConsultationCommandHandlerTests()
        {
            _mockService = new Mock<IConsultationService>();
            _handler = new CreateConsultationCommandHandler(_mockService.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnConsultationId_WhenCreationSucceeds()
        {
            // Arrange
            var command = new CreateConsultationCommand
            {
                IdPatient = 1,
                Doctor = 2,
                StartDate = DateTime.Today,
                Closed = false,
                Result = "Repos recommandé",
                RestDays = 3,
                Description = "Fatigue générale"
            };

            _mockService.Setup(s => s.CreateAsync(command)).ReturnsAsync(42);

            // Act
            var result = await _handler.Handle(command, default);

            // Assert
            result.Should().Be(42);
            _mockService.Verify(s => s.CreateAsync(command), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrowException_WhenServiceFails()
        {
            // Arrange
            var command = new CreateConsultationCommand
            {
                IdPatient = 1,
                Doctor = 2,
                StartDate = DateTime.Today,
                Closed = false,
                Result = "Repos",
                RestDays = 2,
                Description = "Test"
            };

            _mockService.Setup(s => s.CreateAsync(command)).ThrowsAsync(new Exception("Erreur interne"));

            // Act
            Func<Task> act = async () => await _handler.Handle(command, default);

            // Assert
            await act.Should().ThrowAsync<Exception>().WithMessage("Erreur interne");
        }
    }
}
