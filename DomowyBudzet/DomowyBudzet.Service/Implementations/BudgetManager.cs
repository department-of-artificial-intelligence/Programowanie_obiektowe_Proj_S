using DomowyBudzet.DAL;
using DomowyBudzet.DTO.DTOs;
using DomowyBudzet.DTO.Results;
using DomowyBudzet.Mapping;
using DomowyBudzet.Model.DataModels;
using DomowyBudzet.Service.Abstractions;
using DomowyBudzet.Utils;
using Microsoft.EntityFrameworkCore;

namespace DomowyBudzet.Service.Implementations;

public class BudgetManager : BaseService, IBudgetManager {
    public BudgetManager(AppDbContext appDbContext): base(appDbContext) { }

    public decimal GetBalance() {
        return _appDbContext.Transactions.AsNoTracking().AsEnumerable().Sum(x => x.GetSignedAmount());
    }

    public IList<TransactionResult> GetAllTransactions() {
        return _appDbContext.Transactions.AsNoTracking().Include(x => x.Category).AsEnumerable().Select(x => x.ToDto()).ToList();
    }

    public IList<CategoryResult> GetAllCategories() {
        return _appDbContext.Categories.AsNoTracking().AsEnumerable().Select(x => x.ToDto()).ToList();
    }

    public TransactionResult? GetTransactionById(int id) {
        var transaction = _appDbContext.Transactions.AsNoTracking().Include(x => x.Category).FirstOrDefault(x => x.Id == id);
        return transaction?.ToDto();
    }

    public void AddTransaction(TransactionAdd transaction) {
        ArgumentNullException.ThrowIfNull(transaction, "Transaction has to be initialized (can't be null)");
        if(transaction.Amount <= 0)
            throw new ArgumentException("The amount of transaction has to be greater than 0");

        var category = _appDbContext.Categories.FirstOrDefault(x => x.Id == transaction.CategoryId);
        if(category is null)
            throw new KeyNotFoundException($"There is no category with {transaction.CategoryId} ID");

        var entity = transaction.ToEntity(category);
        _appDbContext.Transactions.Add(entity);
        _appDbContext.SaveChanges();
    }

    public void UpdateTransaction(TransactionUpdate transaction, int id) {
        ArgumentNullException.ThrowIfNull(transaction, "Transaction has to be initialized (can't be null)");
        if(transaction.Amount <= 0)
            throw new ArgumentException("The amount of transaction has to be greater than 0");

        var entity = _appDbContext.Transactions.FirstOrDefault(x => x.Id == id);
        var category = _appDbContext.Categories.FirstOrDefault(x => x.Id == transaction.CategoryId);
        if(entity is null)
            throw new KeyNotFoundException($"There is no transaction with {id} ID");
        if(category is null)
            throw new KeyNotFoundException($"There is no category with {transaction.CategoryId} ID");

        transaction.UpdateEntity(entity, category);
        _appDbContext.SaveChanges();
    }

    public void DeleteTransaction(int id) {
        var transaction = _appDbContext.Transactions.FirstOrDefault(x => x.Id == id);
        if(transaction is null)
            throw new KeyNotFoundException($"There is no Transaction in database with {id} ID");

        _appDbContext.Transactions.Remove(transaction);
        _appDbContext.SaveChanges();
    }
}
