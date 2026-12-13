namespace Project.Models.Person
{
    public abstract class Employee
    {
        public const decimal SeniorityRatePerYear = 0.02m;
        public const int MaxSeniorityYears = 10;

        public int Id { get; set; }
        public ContactInfo Contact { get; set; } = null!;
        public DateOnly HireDate { get; set; }
        public decimal Salary { get; set; }
        public decimal Bonus { get; set; }

        public abstract string Position { get; }
        public string FullName => Contact.FullName;



        protected Employee() { }
        protected Employee(ContactInfo contact, DateOnly hireDate, decimal salary)
        {
            Contact = contact;
            HireDate = hireDate;
            Salary = salary;
        }

        public int YearsOfService(DateOnly? onDate = null)
        {
            var date = onDate ?? DateOnly.FromDateTime(DateTime.Today);
            var years = date.Year - HireDate.Year;

            if (HireDate.AddYears(years) > date) years--;
            return Math.Max(years, 0);
        }

        protected decimal SeniorityBonus() =>
            Math.Round(Salary * SeniorityRatePerYear * Math.Min(YearsOfService(), MaxSeniorityYears), 2, MidpointRounding.AwayFromZero);

        public abstract decimal CalculateMonthlySalary();
    }
}
