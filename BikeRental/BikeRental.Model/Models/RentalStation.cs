using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BikeRental.Models;

public class RentalStation(string name)
{
    private readonly List<Bike> _bikes = [];

    public int Id { get; private set; }
    public string Name { get; private set; } = name;
    public IReadOnlyCollection<Bike> Bikes => _bikes.AsReadOnly();
}
