using Microsoft.Extensions.DependencyInjection;
using Shelter.Interfaces;
using Shelter.Services;
using Shelter.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shelter.Tests
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<IAnimalStatisticsService, AnimalStatisticsService>();
            services.AddTransient<IAnimalRepository, AnimalRepository>();
        }
    }
}
