using BankApi.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Tests.Infrastructure;

public static class TestDbContextFactory
{
    public static BankDbContext CreateContext()
    {
        // SQLite en memoria
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<BankDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new BankDbContext(options);
        context.Database.EnsureCreated();

        return context;
    }
}
