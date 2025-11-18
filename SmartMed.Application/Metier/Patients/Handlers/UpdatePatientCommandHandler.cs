using MediatR;
using SmartMed.Application.Metier.Cabinets.Commands;
using SmartMed.Application.Metier.Patients.DTOs;
using SmartMed.Application.Metier.Cabinets.Exceptions;
using SmartMed.Application.Metier.Cabinets.Interfaces;
using SmartMed.Application.Metier.Patients.Commands;
using SmartMed.Application.Metier.Patients.Exceptions;
using SmartMed.Application.Metier.Patients.Interfaces;

namespace SmartMed.Application.Metier.Patients.Handlers
{
    public class UpdatePatientCommandHandler : IRequestHandler<UpdatePatientCommand, bool>
    {
        private readonly IGeneralPatientService _service;

        public UpdatePatientCommandHandler(IGeneralPatientService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(UpdatePatientCommand request, CancellationToken cancellationToken)
        {
            var dto = new GeneralPatientDto
            {
                Id = request.Id,
                Prefix = request.Prefix,
                FirstName = request.FirstName,
                LastName = request.LastName,
                BirthDate = request.BirthDate,
                Adresse = request.Adresse,
                PhoneNumber = request.PhoneNumber,
                CIN = request.CIN,
                Email = request.Email,
                Password = request.Password,
                Gender = request.Gender,
                CNSS = request.CNSS,
                HasAssurance = request.HasAssurance,
                Blood = request.Blood,
                StateCivil = request.StateCivil,
                ConjointFirstName = request.ConjointFirstName,
                ConjointLastName = request.ConjointLastName,
                ConjointBirthDate = request.ConjointBirthDate,
                ConjointPhoneNumber = request.ConjointPhoneNumber,
                ConjointCIN = request.ConjointCIN,
                ConjointEmail = request.ConjointEmail,
                ConjointBlood = request.ConjointBlood,
                Enabled = request.Enabled,
                Id_Cabinet = request.Id_Cabinet,
                CreationDate = request.CreationDate
            };
            var success = await _service.UpdateAsync(request.Id, dto);
            if (!success)
                throw new PatientNotFoundException(request.Id, $"Impossible de mettre à jour : patient {request.Id} introuvable.");

            return true;
        }
    }
}

