using Microsoft.AspNetCore.Identity;
using SmartMed.Domain.Entities.DataIdentity.Users;
using System.Collections.Generic;

namespace SmartMed.Domain.Entities.DataIdentity.Role
{
    public class ApplicationRole : IdentityRole<int>
    {
        public string? Description { get; set; }
        public bool Enabled { get; set; } = true;
        public int? Id_Cabinet { get; set; }

        //  Navigation inverse vers les utilisateurs
        public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
    }
}
