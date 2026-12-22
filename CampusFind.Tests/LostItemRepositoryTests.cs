
using System.Data;
using CampusFind.Data;
using CampusFind.Models;
using CampusFind.Repositories;
using Microsoft.Data.SqlClient;
using Xunit;

namespace CampusFind.Tests;

public class LostItemRepositoryTests : IAsyncLifetime
{
    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=CampusFindTests;Trusted_Connection=True;TrustServerCertificate=True";

    private readonly LostItemRepository _repository;

    public LostItemRepositoryTests()
    {
        _repository = new LostItemRepository(new TestConnectionFactory());
    }

    public async Task InitializeAsync()
    {
        await using var master = new SqlConnection(
            @"Server=(localdb)\MSSQLLocalDB;Database=master;Trusted_Connection=True;TrustServerCertificate=True");

        await master.OpenAsync();

        await using var createDatabase = master.CreateCommand();
        createDatabase.CommandText =
            "IF DB_ID('CampusFindTests') IS NULL CREATE DATABASE CampusFindTests";
        await createDatabase.ExecuteNonQueryAsync();

        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = """
            IF OBJECT_ID('LostItems', 'U') IS NULL
            BEGIN
                CREATE TABLE LostItems
                (
                    LostItemId INT IDENTITY(1,1) PRIMARY KEY,
                    UserId NVARCHAR(450) NOT NULL,
                    CategoryId INT NOT NULL,
                    ItemName NVARCHAR(200) NOT NULL,
                    Description NVARCHAR(MAX) NOT NULL,
                    Location NVARCHAR(200) NOT NULL,
                    LostDate DATETIME2 NOT NULL,
                    ImagePath NVARCHAR(MAX) NULL,
                    Status NVARCHAR(50) NOT NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
                )
            END;

            DELETE FROM LostItems;
            """;

        await command.ExecuteNonQueryAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task AddAsync_ShouldInsertLostItem()
    {
        var item = CreateItem();

        var id = await _repository.AddAsync(item);

        Assert.True(id > 0);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnCorrectLostItem()
    {
        var item = CreateItem();
        var id = await _repository.AddAsync(item);

        var result = await _repository.GetByIdAsync(id);

        Assert.NotNull(result);
        Assert.Equal(item.ItemName, result.ItemName);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateLostItem()
    {
        var item = CreateItem();
        item.LostItemId = await _repository.AddAsync(item);
        item.ItemName = "Updated Laptop";

        var result = await _repository.UpdateAsync(item);
        var updated = await _repository.GetByIdAsync(item.LostItemId);

        Assert.True(result);
        Assert.Equal("Updated Laptop", updated?.ItemName);
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldUpdateStatus()
    {
        var item = CreateItem();
        var id = await _repository.AddAsync(item);

        var result = await _repository.UpdateStatusAsync(
            id, item.UserId, "Recovered");

        var updated = await _repository.GetByIdAsync(id);

        Assert.True(result);
        Assert.Equal("Recovered", updated?.Status);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteLostItem()
    {
        var id = await _repository.AddAsync(CreateItem());

        var result = await _repository.DeleteAsync(id);
        var deleted = await _repository.GetByIdAsync(id);

        Assert.True(result);
        Assert.Null(deleted);
    }

    private static LostItem CreateItem()
    {
        return new LostItem
        {
            UserId = "test-user",
            CategoryId = 1,
            ItemName = "Laptop",
            Description = "Black laptop",
            Location = "Campus Library",
            LostDate = DateTime.Today,
            ImagePath = null,
            Status = "Active"
        };
    }

    private sealed class TestConnectionFactory : IDbConnectionFactory
    {
        public IDbConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
