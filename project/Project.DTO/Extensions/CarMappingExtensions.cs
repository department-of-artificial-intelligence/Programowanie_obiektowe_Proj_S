
namespace Project.DTO.Extensions
{
    using Project.DTO.Car;
    using Project.Model.Entities;

    public static class CarMappingExtensions
    {
        public static Car ToEntity(this CreateCarDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            return new Car(
                dto.OwnerId,
                dto.Brand,
                dto.Model,
                dto.BatteryCapacityKWh);
        }

        public static CarDto ToDto(this Car car)
        {
            ArgumentNullException.ThrowIfNull(car);

            return new CarDto
            {
                CarId = car.CarId,
                OwnerId = car.OwnerId,
                Brand = car.Brand,
                Model = car.Model,
                BatteryCapacityKWh = car.BatteryCapacityKWh,
                IsActive = car.IsActive
            };
        }

        public static void UpdateFromDto(
            this Car car,
            UpdateCarDto dto)
        {
            ArgumentNullException.ThrowIfNull(car);
            ArgumentNullException.ThrowIfNull(dto);

            if (car.CarId != dto.CarId)
                throw new ArgumentException("The car ID in the DTO does not match the entity.");

            car.UpdateDetails(
                dto.Brand,
                dto.Model,
                dto.BatteryCapacityKWh);
        }

    }
}