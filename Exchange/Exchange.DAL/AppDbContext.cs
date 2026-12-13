using Exchange.Model.DataModels;
using Microsoft.EntityFrameworkCore;


namespace Exchange.DAL;

public class AppDbContext : DbContext {
    public DbSet<Network> Networks { get; set; }
    public DbSet<Branch> Branches { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Currency> Currencies { get; set; }
    public DbSet<ExchangeRate> Rates { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Transaction> Transactions { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) {
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.Entity<Currency>(e => {
            e.HasKey(c => c.Code);
            e.Property(c => c.Code).HasMaxLength(3);
        });

        modelBuilder.Entity<Cashier>();
        modelBuilder.Entity<BranchManager>();
        modelBuilder.Entity<NetworkAdmin>();

        modelBuilder.Entity<BuyTransaction>();
        modelBuilder.Entity<SellTransaction>();
        modelBuilder.Entity<CrossExchangeTransaction>();

        foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys()))
            foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
    }

}
