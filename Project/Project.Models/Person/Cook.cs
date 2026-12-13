namespace Project.Models.Person
{
    public class Cook : Employee
    {
        public override string Position => "Kucharz";



        private Cook() { }
        public Cook(ContactInfo contact, DateOnly hireDate, decimal salary) 
            : base(contact, hireDate, salary) { }

        public override decimal CalculateMonthlySalary()
        {
            return Salary + SeniorityBonus() + Bonus; 
        }
    }
}
