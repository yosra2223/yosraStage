using Microsoft.AspNetCore.Identity;
using SmartMed.Domain.Entities.DataIdentity.Role;
using System;

namespace SmartMed.Domain.Entities.DataIdentity.Users
{
    public class ApplicationUser : IdentityUser<int>
    {
        public string Prefix { get; set; } = string.Empty;
        public string First_Name { get; set; } = string.Empty;
        public string Last_Name { get; set; } = string.Empty;
        public bool Enabled { get; set; }
        public DateTime Birth_Date { get; set; }
        public DateTime Creation_Date { get; set; }
        public int? Gender { get; set; }
        public string? Adresse { get; set; }
        public int? Id_Cabinet { get; set; }

        // Clé étrangère vers le rôle
        public int Id_Role { get; set; }

        // Navigation vers ApplicationRole
        public ApplicationRole Role { get; set; }

        // FullName calculé
        public string FullName => $"{Prefix} {First_Name} {Last_Name}";
    }
}
