using BudgetSystem.Model;

namespace BudgetSystem.Tests;

public class SavingsGoalTests {
    [Fact]
    public void AddFunds_LiczyPostep() {
        var cel = new SavingsGoal("Rower", 2000m);
        cel.AddFunds(500m);
        Assert.Equal(25m, cel.ProgressPercent);
        Assert.Equal(1500m, cel.Remaining);
        Assert.False(cel.IsCompleted);
    }

    [Fact]
    public void AddFunds_OsiagniecieCelu() {
        var cel = new SavingsGoal("Rower", 1000m);
        cel.AddFunds(1200m);
        Assert.True(cel.IsCompleted);
        Assert.Equal(100m, cel.ProgressPercent);
        Assert.Equal(0m, cel.Remaining);
    }

    [Fact]
    public void AddFunds_PoOsiagnieciu_Wyjatek() {
        var cel = new SavingsGoal("Rower", 1000m);
        cel.AddFunds(1000m);
        Assert.Throws<InvalidOperationException>(() => cel.AddFunds(1m));
    }

    [Fact]
    public void MonthlyContributionNeeded_DzieliPozostalaKwotePrzezMiesiace() {
        var cel = new SavingsGoal("Wakacje", 6000m, new DateTime(2027, 7, 1));
        cel.AddFunds(1200m);
        // od 01.2027 do 07.2027 = 6 miesięcy, zostało 4800
        Assert.Equal(800m, cel.MonthlyContributionNeeded(new DateTime(2027, 1, 15)));
    }
}
