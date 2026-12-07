using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.Utils;

public static class Extensions {
    public static decimal GetSignedAmount(this Transaction obj) {
        ArgumentNullException.ThrowIfNull(obj, "Transaction obj has to be initialized (can't be null)");

        return obj.Type == TransactionType.Income ? obj.Amount : -obj.Amount;
    }
}
