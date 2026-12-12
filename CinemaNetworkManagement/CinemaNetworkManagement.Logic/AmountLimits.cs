namespace CinemaNetworkManagement.Logic;

public static class AmountLimits
{
    private const decimal UpperLimit = 10_000_000_000_000_000m;

    public static bool IsValidSalary(decimal salary) => salary > 0m && salary < UpperLimit;
    public static bool IsValidLicenseCost(decimal cost) => cost >= 0m && cost < UpperLimit;
}
