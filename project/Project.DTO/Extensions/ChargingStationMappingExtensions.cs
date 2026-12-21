
namespace Project.DTO.Extensions
{
    using Project.DTO.ChargingStation;
    using Project.Model.Entities;

    public static class ChargingStationMappingExtensions
    {
        public static ChargingStation ToEntity(
            this CreateChargingStationDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            return new ChargingStation(
                dto.Name,
                dto.Address,
                dto.PowerKW);
        }

        public static ChargingStationDto ToDto(
            this ChargingStation station)
        {
            ArgumentNullException.ThrowIfNull(station);

            return new ChargingStationDto
            {
                StationId = station.StationId,
                Name = station.Name,
                Address = station.Address,
                PowerKW = station.PowerKW,
                Status = station.Status.ToString()
            };
        }

        public static void UpdateFromDto(
            this ChargingStation station,
            UpdateChargingStationDto dto)
        {
            ArgumentNullException.ThrowIfNull(station);
            ArgumentNullException.ThrowIfNull(dto);

            if (station.StationId != dto.StationId)
                throw new ArgumentException("The station ID in the DTO does not match the entity.");

            station.UpdateDetails(
                dto.Name,
                dto.Address,
                dto.PowerKW);
        }
    }
}
