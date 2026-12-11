namespace CinemaNetworkManagement.Model;

public class Employee : Person
{
    private readonly List<Employment> _employmentHistory = new List<Employment>();

    // Kopia listy pozwala odczytac historie. Nowa umowe dopisuje AddEmployment.
    public List<Employment> EmploymentHistory => new List<Employment>(_employmentHistory);
    public bool IsEmployed => GetActiveEmployment() != null;

    public Employee(int id, string firstName, string lastName) : base(id, firstName, lastName)
    {
    }

    public bool AddEmployment(Employment employment)
    {
        if (employment.Employee != this || IsEmployed ||
            _employmentHistory.Exists(previous => previous.Id == employment.Id))
            return false;

        _employmentHistory.Add(employment);
        return true;
    }

    public Employment? GetActiveEmployment() => _employmentHistory.Find(employment => employment.IsActive);

    public bool EndCurrentEmployment(DateTime endDate) => GetActiveEmployment()?.EndEmployment(endDate) == true;

    public override string GenerateDescription() => $"Pracownik: {base.GenerateDescription()}, zatrudniony: {IsEmployed}";
}
