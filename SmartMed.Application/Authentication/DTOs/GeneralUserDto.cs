using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Authentication.DTOs
{
    public class GeneralUserDto
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Adresse { get; set; }
        public DateTime BirthDate { get; set; }
        public bool Enabled { get; set; }
        public int Id_Role { get; set; }
        public int? Id_Cabinet { get; set; }
    }

}
