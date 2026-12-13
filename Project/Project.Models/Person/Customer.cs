namespace Project.Models.Person
{
    public abstract class Customer
    {
        public int Id { get; set; }
        
        public abstract string DisplayName { get; }

        public abstract decimal GetDiscount();

        protected Customer() { }
    }
}
