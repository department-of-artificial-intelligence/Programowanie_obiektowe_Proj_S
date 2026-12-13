namespace Project.DTO
{
    public class PositionSalaryDto
    {
        public string Position { get; set; } = string.Empty;
        public int EmployeesCount { get; set; }
        public decimal AverageSalary { get; set; }
    }
}
