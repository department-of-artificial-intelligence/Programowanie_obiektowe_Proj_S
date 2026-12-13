namespace Project.Models.Products
{
    public abstract class Product
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public abstract decimal ProductPrice { get; }



        protected Product() { }
        protected Product(string productName)
        {
            ProductName = productName;
        }
    }
}
