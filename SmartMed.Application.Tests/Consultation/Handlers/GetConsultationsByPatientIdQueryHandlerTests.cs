using FluentAssertions;
using Moq;
using SmartMed.Application.Metier.Consultations.DTOs;
using SmartMed.Application.Metier.Consultations.Handlers;
using SmartMed.Application.Metier.Consultations.Interfaces;
using SmartMed.Application.Metier.Consultations.Queries;
using Xunit;

namespace SmartMed.Application.Tests.Consultation.Handlers
{
    public class GetConsultationsByPatientIdQueryHandlerTests
    {
        private readonly Mock<IConsultationService> _mockService;
        private readonly GetConsultationsByPatientIdQueryHandler _handler;

        public GetConsultationsByPatientIdQueryHandlerTests()
        {
            _mockService = new Mock<IConsultationService>();
            _handler = new GetConsultationsByPatientIdQueryHandler(_mockService.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnList_WhenConsultationsExist()
        {
            // Arrange
            var patientId = 1;
            var consultations = new List<GeneralConsultationDto>
            {
                new() { Id = 1, IdPatient = patientId, Doctor = 2, StartDate = DateTime.Today, Closed = false, Result = "Repos", RestDays = 2, Description = "Fatigue" },
                new() { Id = 2, IdPatient = patientId, Doctor = 3, StartDate = DateTime.Today.AddDays(-1), Closed = true, Result = "Guérison", RestDays = 0, Description = "Suivi" }
            };

            _mockService.Setup(s => s.GetByPatientIdAsync(patientId)).ReturnsAsync(consultations);

            // Act
            var result = await _handler.Handle(new GetConsultationsByPatientIdQuery(patientId), default);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().BeEquivalentTo(consultations);
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenNoConsultationsFound()
        {
            // Arrange
            var patientId = 999;
            _mockService.Setup(s => s.GetByPatientIdAsync(patientId)).ReturnsAsync(new List<GeneralConsultationDto>());

            // Act
            var result = await _handler.Handle(new GetConsultationsByPatientIdQuery(patientId), default);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }
    }
}
