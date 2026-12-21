 using Project.DTO.ChargingStation;
using Project.DTO.Extensions;
using Project.Model.Entities;
using Xunit;

namespace Project.Tests.Mappings
{
    public class ChargingStationMappingExtensionsTests
    {
        [Fact]
        public void ToEntity_ShouldCreateStationFromCreateDto()
        {

            var dto = new CreateChargingStationDto
            {
                Name = "Station 1",
                Address = "Warsaw, Poland",
                PowerKW = 150
            };


            ChargingStation station = dto.ToEntity();


            Assert.Equal("Station 1", station.Name);
            Assert.Equal("Warsaw, Poland", station.Address);
            Assert.Equal(150m, station.PowerKW);
            Assert.NotEqual(Guid.Empty, station.StationId);
        }

        [Fact]
        public void ToDto_ShouldMapStationAndStatusAsString()
        {

            var station = new ChargingStation("Station 1", "Warsaw, Poland", 150);
            station.StartCharging();


            ChargingStationDto dto = station.ToDto();


            Assert.Equal(station.StationId, dto.StationId);
            Assert.Equal("Station 1", dto.Name);
            Assert.Equal("Warsaw, Poland", dto.Address);
            Assert.Equal(150m, dto.PowerKW);
            Assert.Equal("InUse", dto.Status);
        }

        [Fact]
        public void UpdateFromDto_ShouldUpdateStationDetails()
        {
    
            var station = new ChargingStation("Station 1", "Warsaw, Poland", 150);

            var dto = new UpdateChargingStationDto
            {
                StationId = station.StationId,
                Name = "Station 2",
                Address = "Krakow, Poland",
                PowerKW = 200
            };

      
            station.UpdateFromDto(dto);

   
            Assert.Equal("Station 2", station.Name);
            Assert.Equal("Krakow, Poland", station.Address);
            Assert.Equal(200m, station.PowerKW);
        }

        [Fact]
        public void UpdateFromDto_ShouldThrowWhenStationIdsDoNotMatch()
        {
            var station = new ChargingStation("Station 1", "Warsaw, Poland", 150);

            var dto = new UpdateChargingStationDto
            {
                StationId = Guid.NewGuid(),
                Name = "Station 2",
                Address = "Krakow, Poland",
                PowerKW = 200
            };

            Assert.Throws<ArgumentException>(() => station.UpdateFromDto(dto));
        }

        [Fact]
        public void UpdateDetails_ShouldRejectInvalidValues()
        {
            var station = new ChargingStation("Station 1", "Warsaw, Poland", 150);

            Assert.Throws<ArgumentException>(() => station.UpdateDetails("", "Addr", 10));
            Assert.Throws<ArgumentException>(() => station.UpdateDetails("Name", " ", 10));
            Assert.Throws<ArgumentOutOfRangeException>(() => station.UpdateDetails("Name", "Addr", 0));

            // Nothing was changed by the failed updates.
            Assert.Equal("Station 1", station.Name);
            Assert.Equal(150m, station.PowerKW);
        }
    }
}
