using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SmartMed.Application.Configuration.Database;

public class SmartMedIA_IntelligenceContextFactory : IDesignTimeDbContextFactory<SmartMedIA_IntelligenceContext>
{
    public SmartMedIA_IntelligenceContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SmartMedIA_IntelligenceContext>();

        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\MSSQLLocalDB;Database=SmartMedIIntelligence;User Id=devtest;Password=test;Trusted_Connection=False;MultipleActiveResultSets=true");

        return new SmartMedIA_IntelligenceContext(optionsBuilder.Options);
    }
}
