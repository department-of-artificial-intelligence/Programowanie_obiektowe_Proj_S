using Project.Models.Products;

namespace Project.Models.Orders
{
    public class OrderItem
    {
        public int Id { get; set; }
        public Product Product { get; set; } = null!;
        public int Counter { get; set; }
        public decimal UnityPrice { get; set; }
        public decimal TotalPrice => UnityPrice * Counter;



        private OrderItem() { }
        public OrderItem(Product product, int counter)
        {
            Product = product;
            Counter = counter;
            UnityPrice = product.ProductPrice;
        }
    }
}
