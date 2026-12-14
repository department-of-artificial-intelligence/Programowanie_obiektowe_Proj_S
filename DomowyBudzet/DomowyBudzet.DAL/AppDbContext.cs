using Microsoft.EntityFrameworkCore;
using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.DAL;

public class AppDbContext : DbContext {
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Category> Categories { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options): base(options) { }
}
