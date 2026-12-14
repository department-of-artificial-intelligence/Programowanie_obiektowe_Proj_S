using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BikeRental.DTO;
using BikeRental.Models;

namespace BikeRental.Extensions;

public static class BikeExtensions
{
    public static BikeDto ToDto(this Bike bike) =>
        new(bike.Id, bike.Model, bike.Type, bike.GetHourlyPrice(), bike.StationId);

    public static string ToDisplayName(this BikeType type) => type switch
    {
        BikeType.City => "miejski",
        BikeType.Mountain => "górski",
        BikeType.Electric => "elektryczny",
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}
