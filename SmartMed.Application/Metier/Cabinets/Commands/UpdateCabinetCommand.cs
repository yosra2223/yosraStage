using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Cabinets.Commands
{
    public class UpdateCabinetCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public int Id_Speciality { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Adresse { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? TvaNumber { get; set; }
        public int DefaultConsultationPrice { get; set; }
        public int? DefaultCurrency { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? Description { get; set; }
        public bool Enabled { get; set; }
    }

}
