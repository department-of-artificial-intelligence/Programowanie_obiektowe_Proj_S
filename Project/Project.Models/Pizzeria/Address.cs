namespace Project.Models.Pizzeria
{
    public record Address
    {
        public string City { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;



        private Address() { }
        public Address(string city, string street, string number)
        {
            City = city;
            Street = street;
            Number = number;
        }

        public override string ToString() => $"Miasto: {City} / Ulica: {Street} / Numer: {Number}";
    }
}
