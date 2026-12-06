namespace Project.Services.Interfaces;

public interface IEmployeeService
{
    Task ChangePosition(int employeeId, string role);
}