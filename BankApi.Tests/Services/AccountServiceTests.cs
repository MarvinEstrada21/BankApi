using BankApi.Services;
using BankApi.Tests.Infrastructure;
using Xunit;

namespace BankApi.Tests.Services;

public class AccountServiceTests
{
    [Fact]
    public async Task CreateAccount_ShouldCreateAccountWithInitialBalanceAndTransaction()
    {
        using var db = TestDbContextFactory.CreateContext();

        var customerService = new CustomerService(db);
        var accountService = new AccountService(db);

        var customer = await customerService.CreateCustomerAsync(
            "Cliente Test",
            new DateTime(1990, 1, 1),
            "Masculino",
            2000m
        );

        var account = await accountService.CreateAccountAsync(customer.Id, initialBalance: 500m);

        Assert.False(string.IsNullOrWhiteSpace(account.AccountNumber));
        Assert.Equal(500m, account.Balance);

        var fromDb = await accountService.GetByAccountNumberAsync(account.AccountNumber);
        Assert.NotNull(fromDb);
        Assert.Single(fromDb!.Transactions);
        Assert.Equal(500m, fromDb.Transactions.First().BalanceAfterTransaction);
    }

    [Fact]
    public async Task GetBalance_ShouldReturnCurrentBalance()
    {
        using var db = TestDbContextFactory.CreateContext();

        var customerService = new CustomerService(db);
        var accountService = new AccountService(db);

        var customer = await customerService.CreateCustomerAsync(
            "Cliente Test",
            new DateTime(1990, 1, 1),
            "Femenino",
            1500m
        );

        var account = await accountService.CreateAccountAsync(customer.Id, 300m);

        var balance = await accountService.GetBalanceAsync(account.AccountNumber);

        Assert.Equal(300m, balance);
    }
}
