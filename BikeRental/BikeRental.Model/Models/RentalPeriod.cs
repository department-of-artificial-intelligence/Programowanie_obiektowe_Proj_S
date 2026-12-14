using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeRental.Models;

public class RentalPeriod(DateTime startUtc)
{
    public DateTime StartUtc { get; private set; } = startUtc;
    public DateTime? EndUtc { get; private set; }

    internal void Finish(DateTime endUtc)
    {
        if (endUtc < StartUtc)
            throw new InvalidOperationException("Data zwrotu nie może poprzedzać daty wypożyczenia.");

        EndUtc = endUtc;
    }
}
