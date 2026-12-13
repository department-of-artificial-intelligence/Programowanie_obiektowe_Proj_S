namespace Project.Models.Person
{
    public class OnlineCustomer : Customer
    {
        public ContactInfo Contact { get; set; } = null!;
        public override string DisplayName => Contact.FullName;
        public override decimal GetDiscount() => 0.1m;



        private OnlineCustomer() { }
        public OnlineCustomer(ContactInfo contact)
        {
            Contact = contact;
        }
    }
}
