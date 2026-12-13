using Exchange.DAL;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Exchange.Tests;

/// <summary>
/// Tworzy AppDbContext na bazie SQLite w pamięci. Każdy test dostaje
/// własną, izolowaną bazę danych, która znika po zwolnieniu obiektu.
/// </summary>
internal sealed class TestDatabase : IDisposable {
    private readonly SqliteConnection _connection;

    public AppDbContext Context { get; }

    public TestDatabase() {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new AppDbContext(options);
        Context.Database.EnsureCreated();
    }

    public void Dispose() {
        Context.Dispose();
        _connection.Dispose();
    }
}
