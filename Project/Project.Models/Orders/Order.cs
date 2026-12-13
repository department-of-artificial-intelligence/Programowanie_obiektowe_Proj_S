using Project.Models.ENUMS;
using Project.Models.Person;

namespace Project.Models.Orders
{
    public abstract class Order
    {
        public int Id { get; set; }
        public Customer Customer { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public OrderStatus Status { get; set; }
        public decimal Discount { get; set; }
        public List<OrderItem> Items { get; set; } = new();

        public decimal TotalPrice =>
            Math.Round(Subtotal * (1 - Discount), 2, MidpointRounding.AwayFromZero);
        public decimal Subtotal => Items.Sum(i => i.TotalPrice);



        protected Order() { }
        protected Order(Customer customer, DateTime createdAt)
        {
            Customer = customer;
            CreatedAt = createdAt;
            Status = OrderStatus.Placed;
            Discount = customer.GetDiscount();
        }
    }
}
