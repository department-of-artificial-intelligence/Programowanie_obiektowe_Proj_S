using CinemaNetworkManagement.Model;
using Microsoft.EntityFrameworkCore;

namespace CinemaNetworkManagement.Dal;

public class CinemaDbContext : DbContext
{
    public CinemaDbContext(DbContextOptions<CinemaDbContext> options) : base(options)
    {
    }

    public DbSet<Cinema> Cinemas => Set<Cinema>();
    public DbSet<ScreeningRoom> ScreeningRooms => Set<ScreeningRoom>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<SeatPool> SeatPools => Set<SeatPool>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Employment> Employments => Set<Employment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Ignore<Person>();
        var cinema = modelBuilder.Entity<Cinema>();
        var seatPool = modelBuilder.Entity<SeatPool>();
        var movie = modelBuilder.Entity<Movie>();
        var ticket = modelBuilder.Entity<Ticket>();
        var employee = modelBuilder.Entity<Employee>();
        var employment = modelBuilder.Entity<Employment>();

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
            modelBuilder.Entity(entity.ClrType).Property("Id").ValueGeneratedNever();

        cinema.HasMany(item => item.Rooms).WithOne(item => item.Cinema)
            .HasForeignKey(item => item.CinemaId).OnDelete(DeleteBehavior.NoAction);
        cinema.Navigation(item => item.Rooms).HasField("_rooms").UsePropertyAccessMode(PropertyAccessMode.Field);

        seatPool.HasOne(item => item.Room).WithMany()
            .HasForeignKey(item => item.RoomId).OnDelete(DeleteBehavior.NoAction);
        seatPool.HasOne(item => item.Movie).WithMany()
            .HasForeignKey(item => item.MovieId).OnDelete(DeleteBehavior.NoAction);
        seatPool.HasMany(item => item.Tickets).WithOne(item => item.SeatPool)
            .HasForeignKey(item => item.SeatPoolId).OnDelete(DeleteBehavior.NoAction);
        seatPool.Navigation(item => item.Tickets).HasField("_tickets").UsePropertyAccessMode(PropertyAccessMode.Field);

        employee.HasMany(item => item.EmploymentHistory).WithOne(item => item.Employee)
            .HasForeignKey(item => item.EmployeeId).OnDelete(DeleteBehavior.NoAction);
        employee.Navigation(item => item.EmploymentHistory).HasField("_employmentHistory")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        employment.HasOne(item => item.Cinema).WithMany()
            .HasForeignKey(item => item.CinemaId).OnDelete(DeleteBehavior.NoAction);

        movie.Property(item => item.LicenseCost).HasPrecision(28, 12);
        ticket.Property(item => item.Price).HasPrecision(28, 12);
        ticket.HasDiscriminator<string>("TicketType")
            .HasValue<RegularTicket>("Normalny")
            .HasValue<ReducedTicket>("Ulgowy");
        employment.Property(item => item.Salary).HasPrecision(28, 12);

        seatPool.HasIndex(item => new { item.RoomId, item.MovieId })
            .IsUnique().HasFilter("[IsOpen] = 1");
        ticket.HasIndex(item => new { item.SeatPoolId, item.Row, item.SeatNumber })
            .IsUnique().HasFilter("[IsCancelled] = 0");
        employment.HasIndex(item => item.EmployeeId).IsUnique().HasFilter("[EndDate] IS NULL");
    }
}
