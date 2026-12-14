using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BikeRental.DTO;
using BikeRental.Extensions;

namespace BikeRental.Services;

public sealed class StatisticsService(BikeRentalManager rentals)
{
    public OverviewDto GetOverview()
    {
        var bikes = rentals.GetBikes();
        var rentalHistory = rentals.GetRentals();
        int available = bikes.Count(bike => bike.StationId.HasValue);
        int completed = rentalHistory.Count(rental => rental.EndUtc.HasValue);

        return new OverviewDto(
            bikes.Count,
            available,
            bikes.Count - available,
            rentalHistory.Count - completed,
            completed,
            bikes.Select(bike => bike.HourlyRate).DefaultIfEmpty().Average(),
            rentalHistory.TotalRevenue(),
            bikes.OrderByDescending(bike => bike.HourlyRate).FirstOrDefault());
    }

    public GroupedStatisticsDto GetGroupedStatistics()
    {
        var rentalHistory = rentals.GetRentals();
        var bikes = rentals.GetBikes()
            .GroupBy(bike => bike.Type)
            .OrderBy(group => group.Key)
            .Select(group => new BikeTypeStatisticsDto(
                group.Key,
                group.Count(),
                group.Count(bike => bike.StationId.HasValue),
                group.Average(bike => bike.HourlyRate)))
            .ToList();

        var byStation = rentalHistory
            .GroupBy(rental => new { rental.StartStationId, rental.StartStation })
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key.StartStationId)
            .Select(group => new StationStatisticsDto(
                group.Key.StartStationId,
                group.Key.StartStation,
                group.Count(),
                group.Count(rental => rental.EndUtc.HasValue),
                group.TotalRevenue()))
            .ToList();

        var byCustomer = rentalHistory
            .GroupBy(rental => new { rental.CustomerId, rental.CustomerName })
            .Select(group => new CustomerStatisticsDto(
                group.Key.CustomerId,
                group.Key.CustomerName,
                group.Count(),
                group.TotalRevenue()))
            .OrderByDescending(customer => customer.Spending)
            .ThenBy(customer => customer.Id)
            .ToList();

        return new GroupedStatisticsDto(bikes, byStation, byCustomer);
    }
}
