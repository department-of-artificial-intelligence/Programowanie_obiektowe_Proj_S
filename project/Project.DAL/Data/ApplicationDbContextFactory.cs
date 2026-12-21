using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Project.DAL.Data
{
    public class ApplicationDbContextFactory
        : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            string currentDirectory = Directory.GetCurrentDirectory();

            string[] possiblePaths =
            {
                currentDirectory,
                Path.Combine(currentDirectory, "Project.UI.ConsoleApp"),
                Path.Combine(currentDirectory, "..", "Project.UI.ConsoleApp")
            };

            string? configurationPath = possiblePaths
                .FirstOrDefault(path =>
                    File.Exists(Path.Combine(path, "appsettings.json")));

            if (configurationPath == null)
            {
                throw new FileNotFoundException(
                    "Could not find appsettings.json.");
            }

            IConfigurationRoot configuration =
                new ConfigurationBuilder()
                    .SetBasePath(configurationPath)
                    .AddJsonFile("appsettings.json")
                    .Build();

            string connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' was not found.");

            var optionsBuilder =
                new DbContextOptionsBuilder<ApplicationDbContext>();

            optionsBuilder.UseSqlServer(connectionString);

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
