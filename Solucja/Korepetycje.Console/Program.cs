using Microsoft.Extensions.DependencyInjection;
using System.Security.Authentication.ExtendedProtection;
using Korepetycje.DAL;
using Korepetycje.Model;

namespace Korepetycje.Console
{
    internal class Program
    {
        public static void Main()
        {
            using var serviceProvider = new ServiceCollection()
                .AddDbContext<AppDbContext>()
                .BuildServiceProvider();
        }
    }
}
