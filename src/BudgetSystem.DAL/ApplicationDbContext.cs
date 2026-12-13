using Microsoft.EntityFrameworkCore;
using BudgetSystem.Model;

namespace BudgetSystem.DAL;

public class ApplicationDbContext : DbContext {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Account> Accounts { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<Income> Incomes { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Budget> Budgets { get; set; }
    public DbSet<SavingsGoal> SavingsGoals { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        // dziedziczenie TPH - jedna tabela Transactions z dyskryminatorem
        modelBuilder.Entity<Expense>();
        modelBuilder.Entity<Income>();

        modelBuilder.Entity<Account>().Property(a => a.Balance).HasPrecision(12, 2);
        modelBuilder.Entity<Account>().Property(a => a.Currency).HasConversion<string>().HasMaxLength(3);
        modelBuilder.Entity<Account>().Property(a => a.Name).HasMaxLength(100);

        modelBuilder.Entity<Transaction>().Property(t => t.Amount).HasPrecision(12, 2);
        modelBuilder.Entity<Transaction>().Property(t => t.Description).HasMaxLength(250);

        modelBuilder.Entity<Category>().Property(c => c.Limit).HasPrecision(12, 2);
        modelBuilder.Entity<Category>().Property(c => c.Name).HasMaxLength(100);
        modelBuilder.Entity<Category>().HasIndex(c => c.Name).IsUnique();

        modelBuilder.Entity<Budget>().Property(b => b.MonthlyLimit).HasPrecision(12, 2);
        modelBuilder.Entity<Budget>().HasIndex(b => new { b.Year, b.Month }).IsUnique();

        modelBuilder.Entity<SavingsGoal>().Property(s => s.TargetAmount).HasPrecision(12, 2);
        modelBuilder.Entity<SavingsGoal>().Property(s => s.CollectedAmount).HasPrecision(12, 2);
        modelBuilder.Entity<SavingsGoal>().Property(s => s.Name).HasMaxLength(100);

        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.Account)
            .WithMany(a => a.Transactions)
            .HasForeignKey(t => t.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        // kategorii z wydatkami nie da się usunąć
        modelBuilder.Entity<Expense>()
            .HasOne(e => e.Category)
            .WithMany(c => c.Expenses)
            .HasForeignKey(e => e.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
