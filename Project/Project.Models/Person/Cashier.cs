using Project.Models.Interfaces;

namespace Project.Models.Person
{
    public class Cashier : Employee, IOrderTaker
    {
        public const decimal CashHandlingAllowance = 100m;
        public decimal TipsTotal { get; set; }
        public override string Position => "Kasjer";



        private Cashier() { }
        public Cashier(ContactInfo contact, DateOnly hireDate, decimal salary)
            : base(contact, hireDate, salary) { }

        public override decimal CalculateMonthlySalary()
        {
            return Salary + CashHandlingAllowance + SeniorityBonus() + Bonus;
        }
    }
}
