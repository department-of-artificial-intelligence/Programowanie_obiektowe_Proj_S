namespace Project.Models.Products
{
    public class Drink : Product
    {
        public double DrinkCapacityL { get; set; }
        public decimal ListPrice { get; set; }
        public override decimal ProductPrice => ListPrice;



        private Drink() { }
        public Drink(string productName, decimal listPrice, double drinkCapacityL) : base(productName)
        {
            ListPrice = listPrice;
            DrinkCapacityL = drinkCapacityL;
        }
    }
}
