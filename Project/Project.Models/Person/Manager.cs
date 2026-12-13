namespace Project.Models.Person
{
    public class Manager : Employee
    {
        public const decimal ManagementBonus = 0.20m;
        public override string Position => "Manager";



        private Manager() { }
        public Manager(ContactInfo contact, DateOnly hireDate, decimal salary)
            : base(contact, hireDate, salary) { }

        public override decimal CalculateMonthlySalary()
        {
            var allowance = Math.Round(Salary * ManagementBonus, 2, MidpointRounding.AwayFromZero);
            return Salary + allowance + SeniorityBonus() + Bonus;
        }
    }
}
