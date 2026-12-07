using Microsoft.EntityFrameworkCore;
using QuotesProject.Data;
using Testcontainers.MsSql;

namespace Quoties.Tests;

public class DatabaseFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _container = new MsSqlBuilder(
        "mcr.microsoft.com/mssql/server:2022-latest"
    ).Build();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        using var context = CreateContext();
        await context.Database.MigrateAsync();
    }

    public QuotesDbContext CreateContext() => new(
        new DbContextOptionsBuilder<QuotesDbContext>()
            .UseSqlServer(_container.GetConnectionString())
            .Options);

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();
}

[CollectionDefinition("Database")]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>;