using Microsoft.EntityFrameworkCore;
using Project.Models.Orders;
using Project.Models.Person;
using Project.Models.Pizzeria;
using Project.Models.Products;

namespace Project.DAL
{
    public class PizzeriaDbContext : DbContext
    {
        public DbSet<PizzaChain> PizzaChains { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        public PizzeriaDbContext(DbContextOptions<PizzeriaDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Manager>();
            modelBuilder.Entity<Cashier>();
            modelBuilder.Entity<Waiter>();
            modelBuilder.Entity<Cook>();
            modelBuilder.Entity<GuestCustomer>();
            modelBuilder.Entity<OnlineCustomer>();
            modelBuilder.Entity<StandardPizza>();
            modelBuilder.Entity<CustomizedPizza>();
            modelBuilder.Entity<Drink>();
            modelBuilder.Entity<LocalOrder>();
            modelBuilder.Entity<OnlineOrder>();

            modelBuilder.Entity<Branch>().OwnsOne(b => b.Address);
            modelBuilder.Entity<Employee>().OwnsOne(e => e.Contact);
            modelBuilder.Entity<OnlineCustomer>().OwnsOne(c => c.Contact);

            modelBuilder.Entity<Branch>()
                .HasOne(b => b.Manager)
                .WithMany();

            modelBuilder.Entity<Branch>()
                .HasMany(b => b.Employees)
                .WithOne();

            modelBuilder.Entity<Pizza>()
                .HasMany(p => p.Ingredients)
                .WithMany()
                .UsingEntity("PizzaIngredients");

            modelBuilder.Entity<CustomizedPizza>()
                .HasMany(p => p.AddedIngredients)
                .WithMany()
                .UsingEntity("CustomizedPizzaAddedIngredients");

            modelBuilder.Entity<CustomizedPizza>()
                .HasMany(p => p.RemovedIngredients)
                .WithMany()
                .UsingEntity("CustomizedPizzaRemovedIngredients");

            foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}