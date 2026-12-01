using Microsoft.EntityFrameworkCore;
using Wypozyczalnia.Model;

namespace Wypozyczalnia.DAL;

public class ApplicationDbContext : DbContext {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options) { }

    public DbSet<Klient> Klienci { get; set; } = null!;
    public DbSet<Rower> Rowery { get; set; } = null!;
    public DbSet<Stacja> Stacje { get; set; } = null!;
    public DbSet<Wypozyczenie> Wypozyczenia { get; set; } = null!;
    public DbSet<Platnosc> Platnosci { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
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