using Microsoft.EntityFrameworkCore;
using Projekt.Models;

namespace Projekt.Repositories.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Osoba> Osoby => Set<Osoba>();
    public DbSet<Uczen> Uczniowie => Set<Uczen>();
    public DbSet<Korepetytor> Korepetytorzy => Set<Korepetytor>();
    public DbSet<Lekcja> Lekcje => Set<Lekcja>();
    public DbSet<Platnosc> Platnosci => Set<Platnosc>();
    public DbSet<Przedmiot> Przedmioty => Set<Przedmiot>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // Uczen and Korepetytor share one table (TPH)
        b.Entity<Osoba>(e =>
        {
            e.UseTphMappingStrategy();
            e.Property(o => o.Name).IsRequired().HasMaxLength(100);
            e.Property(o => o.Surname).IsRequired().HasMaxLength(100);
            e.Property(o => o.Email).IsRequired().HasMaxLength(200);
        });

        b.Entity<Uczen>(e =>
        {
            e.Property(u => u.PoziomNauczania).HasConversion<string>();

            // Own single-column key so SQLite can generate it
            e.OwnsMany(u => u.Oceny, o =>
            {
                o.Property<int>("Id");
                o.HasKey("Id");
            });
        });

        b.Entity<Korepetytor>(e =>
        {
            e.Property(k => k.HourlyRate).HasPrecision(10, 2);

            e.OwnsMany(k => k.AvailableDates, d =>
            {
                d.Property<int>("Id");
                d.HasKey("Id");
            });

            // Przedmiot -> Korepetytorzy: one-to-many
            e.HasOne(k => k.Przedmiot)
                .WithMany()
                .HasForeignKey("PrzedmiotId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Przedmiot>(e =>
        {
            e.Property(p => p.Name).IsRequired().HasMaxLength(100);
            e.Property(p => p.Level).HasConversion<string>();
        });

        b.Entity<Lekcja>(e =>
        {
            e.Property(l => l.Status).HasConversion<string>();
            e.Property(l => l.Cost).HasPrecision(10, 2);

            e.HasOne(l => l.Tutor)
                .WithMany()
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(l => l.Subject)
                .WithMany()
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Lekcja <-> Uczen: many-to-many (join table created by EF)
            e.HasMany(l => l.Students).WithMany();

            e.HasMany(l => l.Payments)
                .WithOne()
                .HasForeignKey(p => p.LessonId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Platnosc>(e =>
        {
            e.Property(p => p.Amount).HasPrecision(10, 2);
            e.Property(p => p.Status).HasConversion<string>();
            e.Property(p => p.Type).HasConversion<string>();
        });
    }
}