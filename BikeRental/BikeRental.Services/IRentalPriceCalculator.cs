using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BikeRental.Models;

namespace BikeRental.Services;

public interface IRentalPriceCalculator
{
    decimal CalculatePrice(Bike bike, TimeSpan duration);
}
