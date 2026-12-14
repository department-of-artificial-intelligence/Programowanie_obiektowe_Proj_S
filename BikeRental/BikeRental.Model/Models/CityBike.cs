using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeRental.Models;

public class CityBike(string model, decimal pricePerHour, int? stationId) : Bike(model, pricePerHour, stationId)
{
    public override BikeType Type => BikeType.City;
    public override decimal GetHourlyPrice() => PricePerHour;
}
