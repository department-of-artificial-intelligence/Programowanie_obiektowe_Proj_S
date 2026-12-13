namespace Project.Models.Person
{
    public class GuestCustomer : Customer
    {
        public override string DisplayName => "Gosc";

        public override decimal GetDiscount() => 0m;

        public GuestCustomer() { }
    }
}
