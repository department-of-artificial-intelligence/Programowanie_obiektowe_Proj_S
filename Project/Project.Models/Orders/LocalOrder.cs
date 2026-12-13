using Project.Models.ENUMS;
using Project.Models.Person;

namespace Project.Models.Orders
{
    public class LocalOrder : Order
    {
        public Employee TakenBy { get; set; } = null!;
        public ServiceType ServiceType { get; set; }



        private LocalOrder() { }
        public LocalOrder(Customer customer, Employee takenBy, ServiceType serviceType, DateTime createdAt)
            : base(customer, createdAt)
        {
            TakenBy = takenBy;
            ServiceType = serviceType;
        }
    }
}
