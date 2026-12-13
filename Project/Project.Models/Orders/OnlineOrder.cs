using Project.Models.Person;

namespace Project.Models.Orders
{
    public class OnlineOrder : Order
    {
        public DateTime? PickupTime { get; set; }



        private OnlineOrder() { }
        public OnlineOrder(OnlineCustomer customer, DateTime? pickupTime, DateTime createdAt)
            : base(customer, createdAt)
        {
            PickupTime = pickupTime;
        }
    }
}
