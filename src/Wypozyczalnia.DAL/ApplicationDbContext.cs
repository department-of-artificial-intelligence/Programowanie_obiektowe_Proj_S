using Microsoft.EntityFrameworkCore;
using Wypozyczalnia.Model;

namespace Wypozyczalnia.DAL;

public class ApplicationDbContext : DbContext {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options) { }

    public DbSet<Klient> Klienci { get; set; }
    public DbSet<Rower> Rowery { get; set; }
    public DbSet<Stacja> Stacje { get; set; }
    public DbSet<Wypozyczenie> Wypozyczenia { get; set; }
    public DbSet<Platnosc> Platnosci { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<RowerMiejski>();
        modelBuilder.Entity<RowerElektryczny>();

        modelBuilder.Entity<Rower>().Property(r => r.CenaZaGodzine).HasPrecision(10, 2);
        modelBuilder.Entity<Platnosc>().Property(p => p.Kwota).HasPrecision(10, 2);

        modelBuilder.Entity<Wypozyczenie>()
            .HasOne(w => w.Platnosc)
            .WithOne()
            .HasForeignKey<Platnosc>("WypozyczenieId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}