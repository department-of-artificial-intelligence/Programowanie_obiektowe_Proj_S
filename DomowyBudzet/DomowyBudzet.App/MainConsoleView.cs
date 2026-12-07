using DomowyBudzet.Service.Abstractions;

namespace DomowyBudzet.App;

public class MainConsoleView {
    private readonly IBudgetManager _budgetManager;
    private readonly IBudgetStatistics _budgetStatistics;

    public MainConsoleView(IBudgetManager budgetManager, IBudgetStatistics budgetStatistics) {
        _budgetManager = budgetManager;
        _budgetStatistics = budgetStatistics;
    }

    public void RunMenu() {
        // później trzeba zrobić
    }
}
