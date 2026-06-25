using FluentAssertions;
using Moq;
using SmartMed.Application.Metier.Consultations.DTOs;
using SmartMed.Application.Metier.Consultations.Handlers;
using SmartMed.Application.Metier.Consultations.Interfaces;
using SmartMed.Application.Metier.Consultations.Queries;
using Xunit;

namespace SmartMed.Application.Tests.Consultation.Handlers
{
    public class GetConsultationByIdQueryHandlerTests
    {
        private readonly Mock<IConsultationService> _mockService;
        private readonly GetConsultationByIdQueryHandler _handler;

        public GetConsultationByIdQueryHandlerTests()
        {
            _mockService = new Mock<IConsultationService>();
            _handler = new GetConsultationByIdQueryHandler(_mockService.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnDto_WhenConsultationExists()
        {
            // Arrange
            var dto = new GeneralConsultationDto
            {
                Id = 10,
                IdPatient = 1,
                Doctor = 2,
                StartDate = DateTime.Today,
                Closed = false,
                Result = "Repos",
                RestDays = 2,
                Description = "Fatigue"
            };

            _mockService.Setup(s => s.GetByIdAsync(dto.Id)).ReturnsAsync(dto);

            // Act
            var result = await _handler.Handle(new GetConsultationByIdQuery(dto.Id), default);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(dto);
        }

        [Fact]
        public async Task Handle_ShouldReturnNull_WhenConsultationNotFound()
        {
            // Arrange
            _mockService.Setup(s => s.GetByIdAsync(999)).ReturnsAsync((GeneralConsultationDto?)null);

            // Act
            var result = await _handler.Handle(new GetConsultationByIdQuery(999), default);

            // Assert
            result.Should().BeNull();
        }
    }
}
