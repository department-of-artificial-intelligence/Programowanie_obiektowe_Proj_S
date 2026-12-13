using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shelter.Model.DataModels;
using Microsoft.EntityFrameworkCore;

namespace Shelter.DAL
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<AnimalShelter> Shelters { get; set; }
        public DbSet<Animal> Animals { get; set; }
        public DbSet<Dog> Dogs { get; set; }
        public DbSet<Cat> Cats { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { 
        }

    }
}
