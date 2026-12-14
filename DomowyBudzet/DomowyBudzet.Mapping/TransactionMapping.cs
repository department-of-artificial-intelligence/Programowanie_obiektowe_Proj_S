using DomowyBudzet.DTO.DTOs;
using DomowyBudzet.DTO.Results;
using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.Mapping;

public static class TransactionMapping {
    public static TransactionResult ToDto(this Transaction obj) {
        return new TransactionResult { Id = obj.Id, Amount = obj.Amount, Type = obj.Type, CategoryId = obj.CategoryId, Category = obj.Category.Type };
    }

    public static Transaction ToEntity(this TransactionAdd obj, Category category) {
        return new Transaction { Amount = obj.Amount, Type = obj.Type, CategoryId = obj.CategoryId, Category = category };
    }

    public static void UpdateEntity(this TransactionUpdate obj, Transaction transaction, Category category) {
        transaction.Amount = obj.Amount;
        transaction.Type = obj.Type;
        transaction.CategoryId = obj.CategoryId;
        transaction.Category = category;
    }
}
