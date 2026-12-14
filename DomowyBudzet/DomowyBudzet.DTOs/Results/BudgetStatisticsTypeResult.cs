using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.DTO.Results;

public class BudgetStatisticsTypeResult : BudgetStatisticsResultBase {
    public TransactionType Type { get; set; }

    public override string ToString() {
        return $"{Type} | {base.ToString()}";
    }
}
