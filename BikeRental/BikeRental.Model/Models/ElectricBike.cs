using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeRental.Models;

public class ElectricBike(string model, decimal pricePerHour, int? stationId) : Bike(model, pricePerHour, stationId)
{
    public override BikeType Type => BikeType.Electric;
    public override decimal GetHourlyPrice() => PricePerHour + 4m;
}
