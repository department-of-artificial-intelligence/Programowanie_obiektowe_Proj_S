using Microsoft.EntityFrameworkCore;
using Project.Model;
using Project.Model.DataModels;

namespace Project.DAL
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<City> Citites { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Dish> Dishs { get; set; }
        public DbSet<DishIngridient> DishIngridients { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Ingridient> Ingridients { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<RestaurantChain> RestaurantChains { get; set; }
        public DbSet<StockItem> StockItems { get; set; }
        public DbSet<Storage> Storages { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        protected override void ConfigureConventions(
            ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);

            configurationBuilder.Properties<decimal>()
                .HavePrecision(18, 3);
        }
    }
}

