namespace DomowyBudzet.DTO.Results;

public abstract class BudgetStatisticsResultBase {
    public decimal TotalAmount { get; set; }
    public decimal AverageAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public decimal MinAmount { get; set; }
    public int TransactionsCount { get; set; }

    public override string ToString() {
        return $"Sum: {TotalAmount:F2} zł | Average: {AverageAmount:F2} | Max: {MaxAmount} | Min: {MinAmount} | Count: {TransactionsCount}";
    }
}
