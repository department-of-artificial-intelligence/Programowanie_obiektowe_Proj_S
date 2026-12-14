using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BikeRental.DAL;
using Microsoft.EntityFrameworkCore.Design;

namespace BikeRental.ConsoleApp;

public sealed class DatabaseDesignFactory : IDesignTimeDbContextFactory<BikeRentalContext>
{
    public BikeRentalContext CreateDbContext(string[] args) =>
        new BikeRentalContextFactory("bike-rental.db").CreateDbContext();
}
