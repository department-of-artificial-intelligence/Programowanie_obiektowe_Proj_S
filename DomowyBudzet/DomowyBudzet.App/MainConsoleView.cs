using DomowyBudzet.DTO.Results;
using DomowyBudzet.Service.Abstractions;
using DomowyBudzet.Model.DataModels;
using DomowyBudzet.DTO.DTOs;

namespace DomowyBudzet.App;

public class MainConsoleView {
    private readonly IBudgetManager _budgetManager;
    private readonly IBudgetStatistics _budgetStatistics;

    public MainConsoleView(IBudgetManager budgetManager, IBudgetStatistics budgetStatistics) {
        ArgumentNullException.ThrowIfNull(budgetManager, "BudgetManager has to be initialized (can't be null)");
        ArgumentNullException.ThrowIfNull(budgetStatistics, "BudgetStatistics has to be initialized (can't be null)");

        _budgetManager = budgetManager;
        _budgetStatistics = budgetStatistics;
    }

    public void RunMenu() {
        bool isRunning = true;

        while(isRunning) {
            Console.Clear();
            Console.WriteLine("---------- Home Budget ----------");
            Console.WriteLine($"Current balance: {_budgetManager.GetBalance():F2} zł");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("1. Display every transaction");
            Console.WriteLine("2. Add transaction");
            Console.WriteLine("3. Update transaction");
            Console.WriteLine("4. Delete transaction");
            Console.WriteLine("5. Statistics by transaction type");
            Console.WriteLine("6. Statistics by category");
            Console.WriteLine("0. Exit");

            Console.Write("\nChoose option: ");
            string? choice = Console.ReadLine();
            Console.WriteLine();

            try {
                switch(choice) {
                    case "0":
                        isRunning = false;
                        break;
                    case "1":
                        ShowTransactionsMenu();
                        break;
                    case "2":
                        AddTransactionMenu();
                        break;
                    case "3":
                        UpdateTransactionMenu();
                        break;
                    case "4":
                        DeleteTransactionMenu();
                        break;
                    case "5":
                        StatisticsByTransactionTypeMenu();
                        break;
                    case "6":
                        StatisticsByCategoryMenu();
                        break;
                    default:
                        Console.WriteLine("Wrong option");
                        break;
                }
            }
            catch(ArgumentNullException err) {
                Console.WriteLine(err.Message);
            }
            catch(ArgumentException err) {
                Console.WriteLine(err.Message);
            }
            catch(KeyNotFoundException err) {
                Console.WriteLine(err.Message);
            }
            catch(Exception) {
                Console.WriteLine("Other exception");
            }
            finally {
                Console.WriteLine("\nPress any key");
                Console.ReadKey();
            }
        }
    }

    private void ShowTransactionsMenu() {
        var transactions = _budgetManager.GetAllTransactions();
        if(transactions.Count == 0)
            Console.WriteLine("There are no transactions");
        else {
            foreach(TransactionResult i in transactions) {
                Console.WriteLine(i);
            }
        }
    }

    private void AddTransactionMenu() {
        Console.WriteLine("Types of transactions:");
        Console.WriteLine("1. Income");
        Console.WriteLine("2. Expense");

        Console.Write("Choose transaction type: ");
        string? choice = Console.ReadLine();
        TransactionType transactionType;
        if(choice == "1")
            transactionType = TransactionType.Income;
        else if(choice == "2")
            transactionType = TransactionType.Expense;
        else
            throw new ArgumentException($"There is no transaction type id like {choice}");

        Console.WriteLine("\nCategories:");
        foreach(CategoryResult i in _budgetManager.GetAllCategories()) {
            Console.WriteLine(i);
        }

        Console.Write("Choose category id: ");
        int id;
        while(!int.TryParse(Console.ReadLine(), out id)) {
            Console.WriteLine("Bad input\n");
            Console.Write("Choose category id: ");
        }

        Console.Write("\nEnter amount of money: ");
        decimal amount;
        while(!decimal.TryParse(Console.ReadLine(), out amount) || amount <= 0) {
            Console.WriteLine("Bad input\n");
            Console.Write("Enter amount of money: ");
        }

        _budgetManager.AddTransaction(new TransactionAdd { Amount = amount, Type = transactionType, CategoryId = id });
        Console.WriteLine("Added successfully");
    }

    private void UpdateTransactionMenu() {
        var transactions = _budgetManager.GetAllTransactions();
        if(transactions.Count == 0) {
            Console.WriteLine("There are no transactions");
            return;
        }
        Console.WriteLine("Transactions:");
        foreach(TransactionResult i in transactions)
            Console.WriteLine(i);

        Console.Write("Choose transaction id to update: ");
        int idToUpdate;
        while(!int.TryParse(Console.ReadLine(), out idToUpdate)) {
            Console.WriteLine("Bad input\n");
            Console.Write("Choose transaction id to update: ");
        }

        Console.WriteLine("\nTypes of transactions:");
        Console.WriteLine("1. Income");
        Console.WriteLine("2. Expense");

        Console.Write("Choose transaction type: ");
        string? choice = Console.ReadLine();
        TransactionType transactionType;
        if(choice == "1")
            transactionType = TransactionType.Income;
        else if(choice == "2")
            transactionType = TransactionType.Expense;
        else
            throw new ArgumentException($"There is no transaction type id like {choice}");

        Console.WriteLine("\nCategories:");
        foreach(CategoryResult i in _budgetManager.GetAllCategories()) {
            Console.WriteLine(i);
        }

        Console.Write("Choose category id: ");
        int id;
        while(!int.TryParse(Console.ReadLine(), out id)) {
            Console.WriteLine("Bad input\n");
            Console.Write("Choose category id: ");
        }

        Console.Write("\nEnter amount of money: ");
        decimal amount;
        while(!decimal.TryParse(Console.ReadLine(), out amount) || amount <= 0) {
            Console.WriteLine("Bad input\n");
            Console.Write("Enter amount of money: ");
        }

        _budgetManager.UpdateTransaction(new TransactionUpdate { Amount = amount, Type = transactionType, CategoryId = id }, idToUpdate);
        Console.WriteLine("Updated successfully");
    }

    private void DeleteTransactionMenu() {
        var transactions = _budgetManager.GetAllTransactions();
        if(transactions.Count == 0) {
            Console.WriteLine("There are no transactions");
            return;
        }
        Console.WriteLine("Transactions:");
        foreach(TransactionResult i in transactions)
            Console.WriteLine(i);

        Console.Write("Choose transaction id to delete: ");
        int id;
        while(!int.TryParse(Console.ReadLine(), out id)) {
            Console.WriteLine("Bad input\n");
            Console.Write("Choose transaction id to delete: ");
        }

        _budgetManager.DeleteTransaction(id);
        Console.WriteLine("Deleted successfully");
    }

    private void StatisticsByTransactionTypeMenu() {
        var statistics = _budgetStatistics.GetStatisticsByType();
        if(statistics.Count == 0) {
            Console.WriteLine("There are no transactions so there are no statistics to display");
            return;
        }

        foreach(BudgetStatisticsTypeResult i in statistics) {
            Console.WriteLine(i);
        }
    }

    private void StatisticsByCategoryMenu() {
        Console.WriteLine("Types of transactions");
        Console.WriteLine("1. Income");
        Console.WriteLine("2. Expense");

        Console.Write("Choose transaction type: ");
        string? choice = Console.ReadLine();
        TransactionType transactionType;
        if(choice == "1")
            transactionType = TransactionType.Income;
        else if(choice == "2")
            transactionType = TransactionType.Expense;
        else
            throw new ArgumentException($"There is no transaction type id like {choice}");

        Console.WriteLine();
        var statistics = _budgetStatistics.GetStatisticsByCategory(transactionType);
        if(statistics.Count == 0) {
            Console.WriteLine("There are no transactions so there are no statistics to display");
            return;
        }

        foreach(BudgetStatisticsCategoryResult i in statistics) {
            Console.WriteLine(i);
        }
    }
}
