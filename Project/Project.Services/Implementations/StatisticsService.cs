using Project.DTO;
using Project.Models.ENUMS;
using Project.Models.Orders;
using Project.Models.Person;
using Project.Models.Pizzeria;
using Project.Services.Abstractions;

namespace Project.Services.Implementations;

public class StatisticsService : IStatisticsService
{
    private List<Order> GetAllOrders(PizzaChain chain)
    {
        return chain.Branches.SelectMany(b => b.Orders).ToList();
    }

    private List<Order> GetValidOrders(PizzaChain chain)
    {
        return GetAllOrders(chain).Where(o => o.Status != OrderStatus.Cancelled).ToList();
    }

    private List<Employee> GetAllEmployees(PizzaChain chain)
    {
        var employees = chain.Branches.SelectMany(b => b.Employees).ToList();
        var managers = chain.Branches.Select(b => b.Manager).ToList();

        employees.AddRange(managers);
        return employees;
    }



    public int GetOrdersCount(PizzaChain chain)
    {
        return GetAllOrders(chain).Count;
    }

    public decimal GetTotalRevenue(PizzaChain chain)
    {
        return GetValidOrders(chain).Sum(o => o.TotalPrice);
    }

    public decimal GetAverageOrderValue(PizzaChain chain)
    {
        var orders = GetValidOrders(chain);
        if (orders.Count == 0)
            return 0;

        return Math.Round(orders.Average(o => o.TotalPrice), 2);
    }

    public ProductDto? GetMostExpensiveProduct(PizzaChain chain)
    {
        var product = chain.Products
            .OrderByDescending(p => p.ProductPrice)
            .FirstOrDefault();

        if (product == null)
            return null;

        return new ProductDto
        {
            Name = product.ProductName,
            Price = product.ProductPrice
        };
    }

    public List<EmployeeDto> GetEmployeesWithMinYears(PizzaChain chain, int years)
    {
        return GetAllEmployees(chain)
            .Where(e => e.YearsOfService() >= years)
            .OrderByDescending(e => e.YearsOfService())
            .Select(e => new EmployeeDto
            {
                FullName = e.FullName,
                Position = e.Position,
                YearsOfService = e.YearsOfService(),
                Salary = e.CalculateMonthlySalary()
            })
            .ToList();
    }

    public List<BranchDto> GetRevenuePerBranch(PizzaChain chain)
    {
        return chain.Branches
            .Select(b => new BranchDto
            {
                BranchAddress = b.Address.ToString(),
                OrdersCount = b.Orders.Count(o => o.Status != OrderStatus.Cancelled),
                Revenue = b.Orders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.TotalPrice)
            })
            .OrderByDescending(b => b.Revenue)
            .ToList();
    }



    public List<OrderStatusCountDto> GetOrdersCountByStatus(PizzaChain chain)
    {
        return GetAllOrders(chain)
            .GroupBy(o => o.Status)
            .Select(g => new OrderStatusCountDto
            {
                Status = g.Key.ToString(),
                Count = g.Count()
            })
            .ToList();
    }

    public List<PositionSalaryDto> GetAverageSalaryByPosition(PizzaChain chain)
    {
        return GetAllEmployees(chain)
            .GroupBy(e => e.Position)
            .Select(g => new PositionSalaryDto
            {
                Position = g.Key,
                EmployeesCount = g.Count(),
                AverageSalary = Math.Round(g.Average(e => e.CalculateMonthlySalary()), 2)
            })
            .OrderByDescending(p => p.AverageSalary)
            .ToList();
    }

    public List<ProductSalesDto> GetTopProducts(PizzaChain chain, int count)
    {
        return GetValidOrders(chain)
            .SelectMany(o => o.Items)
            .GroupBy(i => i.Product.ProductName)
            .Select(g => new ProductSalesDto
            {
                ProductName = g.Key,
                QuantitySold = g.Sum(i => i.Counter),
                Revenue = g.Sum(i => i.TotalPrice)
            })
            .OrderByDescending(p => p.QuantitySold)
            .Take(count)
            .ToList();
    }

    public List<IngredientCategoryDto> GetIngredientsByCategory(PizzaChain chain)
    {
        return chain.Ingredients
            .GroupBy(i => i.Category)
            .Select(g => new IngredientCategoryDto
            {
                Category = g.Key.ToString(),
                Count = g.Count(),
                Ingredients = g.Select(i => i.IngredientName).ToList()
            })
            .OrderBy(c => c.Category)
            .ToList();
    }

    public List<OrderTypeDto> GetRevenueByOrderType(PizzaChain chain)
    {
        return GetValidOrders(chain)
            .GroupBy(o => o is OnlineOrder ? "Online" : "Lokalne")
            .Select(g => new OrderTypeDto
            {
                OrderType = g.Key,
                OrdersCount = g.Count(),
                Revenue = g.Sum(o => o.TotalPrice)
            })
            .ToList();
    }
}