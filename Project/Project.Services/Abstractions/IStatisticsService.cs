using Project.DTO;
using Project.Models.Pizzeria;

namespace Project.Services.Abstractions;

public interface IStatisticsService
{
    int GetOrdersCount(PizzaChain chain);
    decimal GetTotalRevenue(PizzaChain chain);
    decimal GetAverageOrderValue(PizzaChain chain);
    ProductDto? GetMostExpensiveProduct(PizzaChain chain);
    List<EmployeeDto> GetEmployeesWithMinYears(PizzaChain chain, int years);
    List<BranchDto> GetRevenuePerBranch(PizzaChain chain);

    List<OrderStatusCountDto> GetOrdersCountByStatus(PizzaChain chain);
    List<PositionSalaryDto> GetAverageSalaryByPosition(PizzaChain chain);
    List<ProductSalesDto> GetTopProducts(PizzaChain chain, int count);
    List<IngredientCategoryDto> GetIngredientsByCategory(PizzaChain chain);
    List<OrderTypeDto> GetRevenueByOrderType(PizzaChain chain);
}
