using Project.Models.Orders;
using Project.Models.Person;

namespace Project.Models.Pizzeria
{
    public class Branch
    {
        public int Id { get; set; }
        public Address Address { get; set; } = null!;
        public Manager Manager { get; set; } = null!;
        public List<Employee> Employees { get; set; } = new();
        public List<Order> Orders { get; set; } = new();



        private Branch() { }
        public Branch(Address address, Manager manager)
        {
            Address = address;
            Manager = manager;
        }
    }
}
