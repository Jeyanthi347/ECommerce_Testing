
using ECommerceAPI.Data;
using ECommerceAPI.Models;

using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerceAPI.Tests.Fixtures;

public class SqliteIdentityDatabaseFixture : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ServiceProvider _serviceProvider;
    private readonly IServiceScope _scope;

    public ApplicationDbContext Context { get; }

    public UserManager<User> UserManager { get; }

    public RoleManager<IdentityRole> RoleManager { get; }

    public SqliteIdentityDatabaseFixture()
    {
        // Create SQLite in-memory database
        _connection = new SqliteConnection("Data Source=:memory:");

        // Open database connection
        _connection.Open();

        // Create service collection
        var services = new ServiceCollection();

        services.AddLogging();

        // Configure Entity Framework Core to use SQLite
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(_connection));

        // Configure ASP.NET Core Identity
        services.AddIdentity<User, IdentityRole>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;

            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // Build dependency injection container
        _serviceProvider = services.BuildServiceProvider();

        // Create service scope
        _scope = _serviceProvider.CreateScope();

        // Get ApplicationDbContext
        Context = _scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        // Get UserManager
        UserManager = _scope.ServiceProvider
            .GetRequiredService<UserManager<User>>();

        // Get RoleManager
        RoleManager = _scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        // Create database tables
        Context.Database.EnsureCreated();
    }

    // Reset database before each test
    public void ResetDatabase()
    {
        Context.ChangeTracker.Clear();

        Context.Database.EnsureDeleted();

        Context.Database.EnsureCreated();
    }

    // Release resources
    public void Dispose()
    {
        _scope.Dispose();
        _serviceProvider.Dispose();
        _connection.Dispose();
    }
}
