using Project.Models.Interfaces;

namespace Project.Models.Person
{
    public class Waiter : Employee, IOrderTaker
    {
        public decimal TipsTotal { get; set; }
        public override string Position => "Kelner";



        private Waiter() { }
        public Waiter(ContactInfo contact, DateOnly hireDate, decimal salary)
            : base(contact, hireDate, salary) { }

        public override decimal CalculateMonthlySalary()
        {
            return Salary + SeniorityBonus() + Bonus;
        }
    }
}
