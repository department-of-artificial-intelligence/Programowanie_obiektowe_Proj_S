using DomowyBudzet.DAL;
using Microsoft.Extensions.DependencyInjection;
using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.Tests;

public static class Extensions {
    public static void SeedData(this IServiceCollection obj) {
        using var serviceProvider = obj.BuildServiceProvider();
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if(!dbContext.Categories.Any()) {
            var categories = Enum.GetValues<CategoryType>().Select(type => new Category { Type = type }).ToList();
            dbContext.Categories.AddRange(categories);
            dbContext.SaveChanges();
        }

        if(!dbContext.Transactions.Any()) {

            List<Transaction> transactions = [
                new Transaction {
                    Amount = 235m,
                    Type = TransactionType.Income,
                    CategoryId = 1
                },
                new Transaction {
                    Amount = 120m,
                    Type = TransactionType.Income,
                    CategoryId = 1
                },
                new Transaction {
                    Amount = 150m,
                    Type = TransactionType.Expense,
                    CategoryId = 2
                },
                new Transaction {
                    Amount = 450m,
                    Type = TransactionType.Expense,
                    CategoryId = 3
                },
                new Transaction {
                    Amount = 240m,
                    Type = TransactionType.Expense,
                    CategoryId = 3
                }
            ];

            dbContext.Transactions.AddRange(transactions);
            dbContext.SaveChanges();
        }
    }
}
