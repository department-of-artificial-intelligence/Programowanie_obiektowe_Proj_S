using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BikeRental.DTO;

namespace BikeRental.Extensions;

public static class RentalExtensions
{
    public static decimal TotalRevenue(this IEnumerable<RentalDto> rentals) =>
        rentals.Sum(rental => rental.TotalPrice ?? 0m);
}
