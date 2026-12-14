using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.DTO.Results;

public class BudgetStatisticsCategoryResult : BudgetStatisticsResultBase {
    public CategoryType Category { get; set; }

    public override string ToString() {
        return $"{Category} | {base.ToString()}";
    }
}
