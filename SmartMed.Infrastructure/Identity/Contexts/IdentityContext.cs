using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartMed.Domain.Entities.DataIdentity.Role;
using SmartMed.Domain.Entities.DataIdentity.Users;

namespace SmartMed.Infrastructure.Identity.Contexts
{
    public class IdentityContext : IdentityDbContext<ApplicationUser, ApplicationRole, int>
    {
        public IdentityContext(DbContextOptions<IdentityContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            //  Mapping ApplicationUser --> General_User
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.ToTable("General_User");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Prefix).HasMaxLength(20).IsRequired();
                entity.Property(e => e.First_Name).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Last_Name).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Adresse).HasMaxLength(500);
                entity.Property(e => e.PhoneNumber).HasMaxLength(50);
                entity.Property(e => e.Birth_Date).IsRequired();
                entity.Property(e => e.Creation_Date).IsRequired();
                entity.Property(e => e.Enabled).IsRequired();
                entity.Property(e => e.Id_Cabinet);
                entity.Property(e => e.Id_Role).IsRequired();
                entity.Property(e => e.Gender);
                entity.Property(e => e.UserName).HasMaxLength(256);
                entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
                entity.Property(e => e.Email).HasMaxLength(256);
                entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
                entity.Property(e => e.EmailConfirmed).IsRequired();
                entity.Property(e => e.PasswordHash);
                entity.Property(e => e.SecurityStamp);
                entity.Property(e => e.ConcurrencyStamp);
                entity.Property(e => e.PhoneNumberConfirmed).IsRequired();
                entity.Property(e => e.TwoFactorEnabled).IsRequired();
                entity.Property(e => e.LockoutEnd);
                entity.Property(e => e.LockoutEnabled).IsRequired();
                entity.Property(e => e.AccessFailedCount).IsRequired();
            });

            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.Id_Role)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            //  Mapping ApplicationRole → General_Role
            builder.Entity<ApplicationRole>(entity =>
            {
                entity.ToTable("General_Role");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Name).HasMaxLength(256).IsRequired();
                entity.Property(e => e.NormalizedName).HasMaxLength(256);
                entity.Property(e => e.ConcurrencyStamp);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.Enabled).IsRequired();
                entity.Property(e => e.Id_Cabinet);
            });
        }
    }
}
