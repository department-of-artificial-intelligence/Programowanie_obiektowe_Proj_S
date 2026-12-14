using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BikeRental.Models;

namespace BikeRental.Services;

public class HourlyRentalPriceCalculator : IRentalPriceCalculator
{
    public decimal CalculatePrice(Bike bike, TimeSpan duration)
    {
        if (duration < TimeSpan.Zero)
            throw new InvalidOperationException("Czas wypożyczenia nie może być ujemny.");

        decimal hours = Math.Max(1m, decimal.Ceiling((decimal)duration.Ticks / TimeSpan.TicksPerHour));
        return hours * bike.GetHourlyPrice();
    }
}
