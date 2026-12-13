using DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ForumFilmowe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(
                new HostApplicationBuilderSettings
                {
                    Args = args,
                    ContentRootPath = AppContext.BaseDirectory
                });
            string connectionString = builder.Configuration
                .GetConnectionString("ForumFilmoweDb")
                ?? throw new InvalidOperationException("Nie znaleziono connection stringa!");
            builder.Services.AddDbContext<AppDbContext>((options) => options.UseSqlServer(connectionString));

            using var host = builder.Build();
        }
    }
}
