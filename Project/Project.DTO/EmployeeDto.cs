namespace Project.DTO
{
    public class EmployeeDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public int YearsOfService { get; set; }
        public decimal Salary { get; set; }
    }
}
