
using ECommerceAPI.Models;
using ECommerceAPI.Repositories;
using ECommerceAPI.Tests.Fixtures;
using Microsoft.AspNetCore.Identity;
using Xunit;

namespace ECommerceAPI.Tests.Repositories;

public class AuthRepositoryTests : IClassFixture<SqliteIdentityDatabaseFixture>
{
    private readonly SqliteIdentityDatabaseFixture _fixture;
    private readonly AuthRepository _repository;

    public AuthRepositoryTests(SqliteIdentityDatabaseFixture fixture)
    {
        _fixture = fixture;

        _fixture.ResetDatabase();

        _repository = new AuthRepository(_fixture.UserManager);
    }


    [Fact]
    public async Task GetUserByEmailAsync_ShouldReturnUser_WhenUserExists()
    {
        // Arrange: Create a test user
        var user = new User
        {
            FullName = "Arun Kumar",
            UserName = "arun@gmail.com",
            Email = "arun@gmail.com",
            EmailConfirmed = true,
            IsActive = true
        };

        // Save user in SQLite using UserManager
        var createResult = await _fixture.UserManager.CreateAsync(
            user, "Test@1234");

        // Act: Get user by email using AuthRepository
        var result = await _repository.GetUserByEmailAsync("arun@gmail.com");

        // Assert
        Assert.True(createResult.Succeeded);

        Assert.NotNull(result);

        Assert.Equal("arun@gmail.com", result.Email);

        Assert.Equal("Arun Kumar", result.FullName);
    }

    [Fact]
    public async Task GetUserByEmailAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange: No user is created in the database

        // Act: Search for an email that does not exist
        var result = await _repository.GetUserByEmailAsync(
            "unknown@gmail.com");

        // Assert: The result should be null
        Assert.Null(result);
    }
    [Fact]
    public async Task CreateUserAsync_ShouldReturnSuccess_WhenUserIsValid()
    {
        // Arrange: Create a new user
        var user = new User
        {
            FullName = "Priya Kumar",
            UserName = "priya@gmail.com",
            Email = "priya@gmail.com",
            EmailConfirmed = true,
            IsActive = true
        };

        // Act: Create the user using AuthRepository
        var result = await _repository.CreateUserAsync(
            user, "Test@1234");

        // Assert: Check whether user creation succeeded
        Assert.True(result.Succeeded);

        // Verify that the user was saved in SQLite
        var savedUser = await _fixture.UserManager.FindByEmailAsync(
            "priya@gmail.com");

        Assert.NotNull(savedUser);
        Assert.Equal("Priya Kumar", savedUser.FullName);
    }

    [Fact]
    public async Task CheckPasswordAsync_ShouldReturnTrue_WhenPasswordIsCorrect()
    {
        // Arrange: Create a test user
        var user = new User
        {
            FullName = "Karthik Kumar",
            UserName = "karthik@gmail.com",
            Email = "karthik@gmail.com",
            EmailConfirmed = true,
            IsActive = true
        };

        // Save the user with a password
        var createResult = await _fixture.UserManager.CreateAsync(
            user, "Test@1234");

        Assert.True(createResult.Succeeded);

        // Act: Check the correct password using AuthRepository
        var result = await _repository.CheckPasswordAsync(
            user, "Test@1234");

        // Assert: Password should be correct
        Assert.True(result);
    }

    [Fact]
    public async Task CheckPasswordAsync_ShouldReturnFalse_WhenPasswordIsIncorrect()
    {
        // Arrange: Create a test user
        var user = new User
        {
            FullName = "Karthik Kumar",
            UserName = "karthik@gmail.com",
            Email = "karthik@gmail.com",
            EmailConfirmed = true,
            IsActive = true
        };

        // Save the user with the correct password
        var createResult = await _fixture.UserManager.CreateAsync(
            user, "Test@1234");

        Assert.True(createResult.Succeeded);

        // Act: Check using an incorrect password
        var result = await _repository.CheckPasswordAsync(
            user, "Wrong@1234");

        // Assert: Password should be incorrect
        Assert.False(result);
    }

    [Fact]
    public async Task GetUserRolesAsync_ShouldReturnAssignedRoles()
    {
        // Arrange: Create a role
        var role = new IdentityRole("Customer");

        var roleResult = await _fixture.RoleManager.CreateAsync(role);

        Assert.True(roleResult.Succeeded);

        // Create a test user
        var user = new User
        {
            FullName = "Priya Kumar",
            UserName = "priya@gmail.com",
            Email = "priya@gmail.com",
            EmailConfirmed = true,
            IsActive = true
        };

        var createResult = await _fixture.UserManager.CreateAsync(
            user, "Test@1234");

        Assert.True(createResult.Succeeded);

        // Assign Customer role to the user
        var addRoleResult = await _fixture.UserManager.AddToRoleAsync(
            user, "Customer");

        Assert.True(addRoleResult.Succeeded);

        // Act: Get the user's roles using AuthRepository
        var result = await _repository.GetUserRolesAsync(user);

        // Assert: Verify the assigned role
        Assert.Contains("Customer", result);
    }

    [Fact]
    public async Task AddToRoleAsync_ShouldReturnSuccess_WhenRoleExists()
    {
        // Arrange: Create a Customer role
        var role = new IdentityRole("Customer");

        var roleResult = await _fixture.RoleManager.CreateAsync(role);

        Assert.True(roleResult.Succeeded);

        // Create a test user
        var user = new User
        {
            FullName = "Arun Kumar",
            UserName = "arun@gmail.com",
            Email = "arun@gmail.com",
            EmailConfirmed = true,
            IsActive = true
        };

        var createResult = await _fixture.UserManager.CreateAsync(
            user, "Test@1234");

        Assert.True(createResult.Succeeded);

        // Act: Assign Customer role using AuthRepository
        var result = await _repository.AddToRoleAsync(
            user, "Customer");

        // Assert: Verify role assignment succeeded
        Assert.True(result.Succeeded);

        // Verify that the role was actually assigned
        var assignedRoles = await _fixture.UserManager.GetRolesAsync(user);

        Assert.Contains("Customer", assignedRoles);
    }
}
