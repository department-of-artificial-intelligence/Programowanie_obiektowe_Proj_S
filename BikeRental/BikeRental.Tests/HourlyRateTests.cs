using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BikeRental.Models;
using BikeRental.Services;

namespace BikeRental.Tests;

public class HourlyRateTests
{
    [Theory]
    [InlineData(0, 5)]
    [InlineData(60, 5)]
    [InlineData(61, 10)]
    public void ChargesForEachStartedHourWithOneHourMinimum(int minutes, int expected)
    {
        var bike = new CityBike("Miejski", 5m, 1);
        var calculator = new HourlyRentalPriceCalculator();

        Assert.Equal(expected, calculator.CalculatePrice(bike, TimeSpan.FromMinutes(minutes)));
    }
}
