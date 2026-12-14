using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeRental.Models;

public class Rental
{
    public int Id { get; private set; }
    public int CustomerId { get; private set; }
    public int BikeId { get; private set; }
    public int StartStationId { get; private set; }
    public int? ReturnStationId { get; private set; }
    public Customer Customer { get; private set; } = null!;
    public Bike Bike { get; private set; } = null!;
    public RentalStation StartStation { get; private set; } = null!;
    public RentalStation? ReturnStation { get; private set; }
    public RentalPeriod Period { get; private set; } = null!;
    public decimal? TotalPrice { get; private set; }
    public bool IsActive => ReturnStationId is null;

    private Rental()
    {
    }

    public Rental(Customer customer, Bike bike, RentalStation startStation, DateTime startUtc)
    {
        CustomerId = customer.Id;
        BikeId = bike.Id;
        StartStationId = startStation.Id;
        Customer = customer;
        Bike = bike;
        StartStation = startStation;
        Period = new RentalPeriod(startUtc);
    }

    public void Complete(RentalStation returnStation, DateTime endUtc, decimal price)
    {
        if (!IsActive)
            throw new InvalidOperationException("To wypożyczenie jest już zakończone.");

        Period.Finish(endUtc);
        ReturnStationId = returnStation.Id;
        ReturnStation = returnStation;
        TotalPrice = price;
    }
}
