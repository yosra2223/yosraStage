using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Patients.Commands
{
    public class UpdatePatientCommand : IRequest<bool>
    {
        public int Id { get; set; }

        public string? Prefix { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public DateOnly? BirthDate { get; set; }

        public string? Adresse { get; set; }

        public string? PhoneNumber { get; set; }

        public string? CIN { get; set; }

        public string? Email { get; set; }

        public string? Password { get; set; }

        public int? Gender { get; set; }

        public string? CNSS { get; set; }

        public bool? HasAssurance { get; set; }

        public int? Blood { get; set; }

        public int? StateCivil { get; set; }

        public string? ConjointFirstName { get; set; }

        public string? ConjointLastName { get; set; }

        public DateOnly? ConjointBirthDate { get; set; }

        public string? ConjointPhoneNumber { get; set; }

        public string? ConjointCIN { get; set; }

        public string? ConjointEmail { get; set; }

        public int? ConjointBlood { get; set; }

        public DateTime? CreationDate { get; set; }

        public bool? Enabled { get; set; }

        public int? Id_Cabinet { get; set; }
    }

}
