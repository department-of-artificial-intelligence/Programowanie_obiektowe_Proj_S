using BudgetSystem.Utils.Abstractions;

namespace BudgetSystem.DTO.Reports;

// klasa widokowa - podsumowanie jednego miesiąca w raporcie rocznym
public class MonthSummary : IPrintable {
    public int Month { get; set; }
    public decimal Income { get; set; }
    public decimal Expenses { get; set; }
    public decimal Balance => Income - Expenses;

    public override string ToString() =>
        $"{Month:00}: przychody {Income,10:N2} | wydatki {Expenses,10:N2} | bilans {Balance,10:+#,##0.00;-#,##0.00;0.00}";
}
