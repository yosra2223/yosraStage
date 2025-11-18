using Microsoft.AspNetCore.Identity;
using SmartMed.Domain.Entities.DataIdentity.Users;

namespace SmartMed.WebApi.Configurations
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
        {
            var email = "test@smartmed.tn";
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                var newUser = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    First_Name = "Mohamed",
                    Last_Name = "Grira",
                    Prefix = "Dr",
                    Id_Role = 2,
                    Enabled = true,
                    Birth_Date = DateTime.Parse("1990-05-15"),
                    Creation_Date = DateTime.UtcNow
                };

                await userManager.CreateAsync(newUser, "Test@123");
            }
        }
    }

}
