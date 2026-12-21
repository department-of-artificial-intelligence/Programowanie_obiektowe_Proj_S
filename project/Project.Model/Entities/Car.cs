using Project.Model.Interfaces;

namespace Project.Model.Entities
{
    public sealed class Car : ICar
    {
        public Guid CarId { get; private set;} = Guid.NewGuid();
        public Guid OwnerId { get; private set; }
        public string Brand { get; private set; }
        public string Model { get; private set; }
        public decimal BatteryCapacityKWh { get; private set; }
        public bool IsActive { get; private set; } = true;

        public Car(Guid ownerId, string brand, string model, decimal batteryCapacityKWh)
        {
            if (ownerId == Guid.Empty) throw new ArgumentException("Incorrect owner ID. Owner ID cannot be empty.");
            if (string.IsNullOrWhiteSpace(brand)) throw new ArgumentException("Incorrect car brand. Car brand cannot be empty.");
            if (string.IsNullOrWhiteSpace(model)) throw new ArgumentException("Incorrect car model. Car model cannot be empty.");
            if (batteryCapacityKWh <= 0) throw new ArgumentOutOfRangeException(nameof(batteryCapacityKWh), "Incorrect battery capacity. Battery capacity must be greater than 0.");

            OwnerId = ownerId;
            Brand = brand;
            Model = model;
            BatteryCapacityKWh = batteryCapacityKWh;
        }

        private Car()
        {
            Brand = string.Empty;
            Model = string.Empty;
        }

        public void UpdateDetails(
            string brand,
            string model,
            decimal batteryCapacityKWh)
        {
            if (string.IsNullOrWhiteSpace(brand))
                throw new ArgumentException("Car brand cannot be empty.");

            if (string.IsNullOrWhiteSpace(model))
                throw new ArgumentException("Car model cannot be empty.");

            if (batteryCapacityKWh <= 0)
                throw new ArgumentOutOfRangeException(nameof(batteryCapacityKWh), "Battery capacity must be greater than 0.");

            Brand = brand;
            Model = model;
            BatteryCapacityKWh = batteryCapacityKWh;
        }

        // Inactive cars keep their history but cannot start new charging sessions.
        public void Deactivate() => IsActive = false;

        public void Activate() => IsActive = true;
    }
}
