using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

namespace BikeRental.DAL;

public static class BikeRentalDatabase
{
    public static BikeRentalContextFactory Open(string? file = null)
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BikeRental");

        string path = Path.GetFullPath(file ?? Path.Combine(folder, "bike-rental.db"));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        var factory = new BikeRentalContextFactory(path);
        using var db = factory.CreateDbContext();
        db.Database.Migrate();

        return factory;
    }
}