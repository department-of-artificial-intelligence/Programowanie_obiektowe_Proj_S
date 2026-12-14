using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BikeRental.DAL;

public sealed class BikeRentalContextFactory : IDbContextFactory<BikeRentalContext>
{
    private readonly DbContextOptions<BikeRentalContext> _options;

    public BikeRentalContextFactory(string databasePath)
    {
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            ForeignKeys = true,
            Pooling = false
        };

        _options = new DbContextOptionsBuilder<BikeRentalContext>()
            .UseSqlite(connectionString.ToString())
            .Options;
    }

    public BikeRentalContext CreateDbContext() => new(_options);
}
