using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace JobOffers.DAL;

public class JobOffersDbContextFactory : IDesignTimeDbContextFactory<JobOffersDbContext>
{
    public JobOffersDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<JobOffersDbContext>();
        optionsBuilder.UseSqlite("Data Source=joboffers.db");
        return new JobOffersDbContext(optionsBuilder.Options);
    }
}