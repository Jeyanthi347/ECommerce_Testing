
using ECommerceAPI.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Tests.Fixtures;

public class SqliteDatabaseFixture : IDisposable
{
    private readonly SqliteConnection _connection;

    public ApplicationDbContext Context { get; }

    public SqliteDatabaseFixture()
    {
        // Create SQLite in-memory database
        _connection = new SqliteConnection("Data Source=:memory:");

        // Open database connection
        _connection.Open();

        // Configure Entity Framework Core to use SQLite
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        // Create ApplicationDbContext
        Context = new ApplicationDbContext(options);

        // Create database tables
        Context.Database.EnsureCreated();
    }

    // Reset database before each test
    public void ResetDatabase()
    {
        // Clear tracked entities
        Context.ChangeTracker.Clear();

        // Delete existing database tables
        Context.Database.EnsureDeleted();

        // Create fresh database tables
        Context.Database.EnsureCreated();
    }

    // Release database resources
    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
