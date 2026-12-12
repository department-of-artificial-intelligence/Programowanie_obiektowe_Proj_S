namespace CinemaNetworkManagement.Model;

public class Employment
{
    public int Id { get; private set; }
    public int EmployeeId { get; private set; }
    public Employee Employee { get; private set; } = null!;
    public int CinemaId { get; private set; }
    public Cinema Cinema { get; private set; } = null!;
    public string Position { get; private set; } = null!;
    public decimal Salary { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public bool IsActive => EndDate == null;

    private Employment() { }

    public Employment(int id, Employee employee, Cinema cinema, string position, decimal salary, DateTime startDate)
    {
        Id = id;
        EmployeeId = employee.Id;
        Employee = employee;
        CinemaId = cinema.Id;
        Cinema = cinema;
        Position = position;
        Salary = salary;
        StartDate = startDate;
    }

    public bool EndEmployment(DateTime endDate)
    {
        if (!IsActive || endDate < StartDate)
            return false;

        EndDate = endDate;
        return true;
    }
}
