using CinemaNetwork.Domain;
using Microsoft.EntityFrameworkCore;

namespace CinemaNetwork.Persistence;

public sealed class CinemaDbContext : DbContext
{
    public CinemaDbContext(DbContextOptions<CinemaDbContext> options) : base(options)
    {
    }

    public DbSet<Cinema> Cinemas => Set<Cinema>();
    public DbSet<Hall> Halls => Set<Hall>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Screening> Screenings => Set<Screening>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Ticket>()
            .HasIndex(t => new { t.ScreeningId, t.SeatId })
            .IsUnique()
            .HasFilter($"[Status] <> {(int)TicketStatus.Cancelled}");

        modelBuilder.Entity<Screening>()
            .Property(s => s.BasePrice)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Ticket>()
            .Property(t => t.FinalPrice)
            .HasColumnType("decimal(18,2)");
    }
}