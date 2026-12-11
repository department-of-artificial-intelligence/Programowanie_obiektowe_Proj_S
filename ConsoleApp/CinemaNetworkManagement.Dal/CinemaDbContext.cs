using CinemaNetworkManagement.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaNetworkManagement.Dal;
public class CinemaDbContext : DbContext
{
    public CinemaDbContext(DbContextOptions<CinemaDbContext> options)  : base(options){}
    public DbSet<Cinema> Cinemas => Set<Cinema>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var cinema = modelBuilder.Entity<Cinema>();
        cinema.HasKey(item => item.Id);
        cinema.Property(item => item.Id).ValueGeneratedNever();
        cinema.Ignore(item => item.Rooms);
        cinema.Ignore(item => item.Customers);
    }
}