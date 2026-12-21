using Project.DTO.Car;
using Project.DTO.Extensions;
using Project.Model.Entities;
using Xunit;

namespace Project.Tests.Mappings
{
    public class CarMappingExtensionsTests
    {
        [Fact]
        public void ToEntity_ShouldCreateCarFromCreateCarDto()
        {
            var ownerId = Guid.NewGuid();

            var dto = new CreateCarDto
            {
                OwnerId = ownerId,
                Brand = "Tesla",
                Model = "Model 3",
                BatteryCapacityKWh = 75
            };

            Car car = dto.ToEntity();

            Assert.NotNull(car);
            Assert.Equal(ownerId, car.OwnerId);
            Assert.Equal("Tesla", car.Brand);
            Assert.Equal("Model 3", car.Model);
            Assert.Equal(75, car.BatteryCapacityKWh);
            Assert.NotEqual(Guid.Empty, car.CarId);
        }

        [Fact]
        public void ToDto_ShouldMapCarToCarDto()
        {
            var ownerId = Guid.NewGuid();

            var car = new Car(
                ownerId,
                "Tesla",
                "Model 3",
                75);

            CarDto dto = car.ToDto();

            Assert.NotNull(dto);
            Assert.Equal(car.CarId, dto.CarId);
            Assert.Equal(ownerId, dto.OwnerId);
            Assert.Equal("Tesla", dto.Brand);
            Assert.Equal("Model 3", dto.Model);
            Assert.Equal(75, dto.BatteryCapacityKWh);
        }

        [Fact]
        public void UpdateFromDto_ShouldUpdateCarDetails()
        {
            var car = new Car(
                Guid.NewGuid(),
                "Tesla",
                "Model 3",
                75);

            var dto = new UpdateCarDto
            {
                CarId = car.CarId,
                Brand = "Tesla",
                Model = "Model Y",
                BatteryCapacityKWh = 82
            };

            car.UpdateFromDto(dto);

            Assert.Equal("Tesla", car.Brand);
            Assert.Equal("Model Y", car.Model);
            Assert.Equal(82, car.BatteryCapacityKWh);
        }

        [Fact]
        public void UpdateFromDto_ShouldThrowWhenCarIdsDoNotMatch()
        {

            var car = new Car(
                Guid.NewGuid(),
                "Tesla",
                "Model 3",
                75);

            var dto = new UpdateCarDto
            {
                CarId = Guid.NewGuid(),
                Brand = "BMW",
                Model = "i4",
                BatteryCapacityKWh = 80
            };

            Assert.Throws<ArgumentException>(
                () => car.UpdateFromDto(dto));
        }
    }
}