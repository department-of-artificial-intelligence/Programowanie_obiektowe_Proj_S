using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BikeRental.Models;

namespace BikeRental.DTO;

public record StationDto(int Id, string Name);
public record CustomerDto(int Id, string Name, string Email);
public record BikeDto(int Id, string Model, BikeType Type, decimal HourlyRate, int? StationId);
public record StationInventoryDto(StationDto Station, IReadOnlyList<BikeDto> Bikes);

public record RentalDto(
    int Id,
    int CustomerId,
    string CustomerName,
    string BikeModel,
    int StartStationId,
    string StartStation,
    string? ReturnStation,
    DateTime StartUtc,
    DateTime? EndUtc,
    decimal? TotalPrice);
