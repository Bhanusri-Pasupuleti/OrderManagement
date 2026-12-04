using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Infrastructure.Persistence;

namespace OrderManagement.UnitTests.Common;

public sealed class SqliteTestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;
    public SqliteTestDatabase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        using var context = CreateContext();
        context.Database.EnsureCreated();
    }

    public AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlite(_connection).Options;

        return new AppDbContext(options);
    }

    public void Dispose()=> _connection.Dispose();
}