using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BikeRental.Models;

namespace BikeRental.DTO;

public record OverviewDto(
    int TotalBikes,
    int AvailableBikes,
    int RentedBikes,
    int ActiveRentals,
    int CompletedRentals,
    decimal AverageHourlyRate,
    decimal Revenue,
    BikeDto? MostExpensiveBike);

public record BikeTypeStatisticsDto(BikeType Type, int Total, int Available, decimal AverageHourlyRate);
public record StationStatisticsDto(int Id, string Name, int Rentals, int Completed, decimal Revenue);
public record CustomerStatisticsDto(int Id, string Name, int Rentals, decimal Spending);

public record GroupedStatisticsDto(
    IReadOnlyList<BikeTypeStatisticsDto> Bikes,
    IReadOnlyList<StationStatisticsDto> Stations,
    IReadOnlyList<CustomerStatisticsDto> Customers);
