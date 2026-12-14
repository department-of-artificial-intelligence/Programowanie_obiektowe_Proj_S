using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BikeRental.Interfaces;

namespace BikeRental.Models;

public abstract class Bike : IRentable
{
    public int Id { get; private set; }
    public string Model { get; private set; }
    public decimal PricePerHour { get; private set; }
    public int? StationId { get; private set; }
    public bool IsAvailable => StationId.HasValue;
    public abstract BikeType Type { get; }

    protected Bike(string model, decimal pricePerHour, int? stationId)
    {
        Model = model;
        PricePerHour = pricePerHour;
        StationId = stationId;
    }

    public abstract decimal GetHourlyPrice();

    public void Rent()
    {
        if (!IsAvailable)
            throw new InvalidOperationException("Ten rower jest już wypożyczony.");

        StationId = null;
    }

    public void Return(int stationId)
    {
        if (IsAvailable)
            throw new InvalidOperationException("Ten rower jest już w punkcie.");

        StationId = stationId;
    }
}
