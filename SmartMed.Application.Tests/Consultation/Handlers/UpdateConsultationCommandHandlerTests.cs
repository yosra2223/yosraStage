using FluentAssertions;
using Moq;
using SmartMed.Application.Metier.Consultations.Commands;
using SmartMed.Application.Metier.Consultations.Exceptions;
using SmartMed.Application.Metier.Consultations.Handlers;
using SmartMed.Application.Metier.Consultations.Interfaces;
using Xunit;

namespace SmartMed.Application.Tests.Consultation.Handlers
{
    public class UpdateConsultationCommandHandlerTests
    {
        private readonly Mock<IConsultationService> _mockService;
        private readonly UpdateConsultationCommandHandler _handler;

        public UpdateConsultationCommandHandlerTests()
        {
            _mockService = new Mock<IConsultationService>();
            _handler = new UpdateConsultationCommandHandler(_mockService.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnTrue_WhenUpdateSucceeds()
        {
            // Arrange
            var command = new UpdateConsultationCommand
            {
                Id = 10,
                IdPatient = 1,
                Doctor = 2,
                StartDate = DateTime.Today,
                Closed = true,
                Result = "Guérison complète",
                RestDays = 0,
                Description = "Suivi post-opératoire"
            };

            _mockService.Setup(s => s.UpdateAsync(command)).ReturnsAsync(true);

            // Act
            var result = await _handler.Handle(command, default);

            // Assert
            result.Should().BeTrue();
            _mockService.Verify(s => s.UpdateAsync(command), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrowNotFoundException_WhenConsultationDoesNotExist()
        {
            // Arrange
            var command = new UpdateConsultationCommand
            {
                Id = 999,
                IdPatient = 1,
                Doctor = 2,
                StartDate = DateTime.Today,
                Closed = false,
                Result = "Repos",
                RestDays = 2,
                Description = "Test"
            };

            _mockService.Setup(s => s.UpdateAsync(command))
                        .ThrowsAsync(new ConsultationNotFoundException(command.Id));

            // Act
            Func<Task> act = async () => await _handler.Handle(command, default);

            // Assert
            await act.Should().ThrowAsync<ConsultationNotFoundException>()
                     .WithMessage($"Consultation {command.Id} introuvable.");
        }
    }
}
