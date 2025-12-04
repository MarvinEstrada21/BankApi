using BankApi.Services;
using BankApi.Tests.Infrastructure;
using Xunit;

namespace BankApi.Tests.Services;

public class TransactionServiceTests
{
    [Fact]
    public async Task Deposit_ShouldIncreaseBalance_AndCreateTransaction()
    {
        using var db = TestDbContextFactory.CreateContext();

        var customerService = new CustomerService(db);
        var accountService = new AccountService(db);
        var txService = new TransactionService(db);

        var customer = await customerService.CreateCustomerAsync(
            "Cliente Depósito",
            new DateTime(1990, 1, 1),
            "Masculino",
            1000m
        );

        var account = await accountService.CreateAccountAsync(customer.Id, 0m);

        var tx = await txService.DepositAsync(account.AccountNumber, 250m);

        Assert.Equal(250m, tx.Amount);
        Assert.Equal(250m, tx.BalanceAfterTransaction);

        var balance = await accountService.GetBalanceAsync(account.AccountNumber);
        Assert.Equal(250m, balance);
    }

    [Fact]
    public async Task Withdraw_ShouldDecreaseBalance_AndCreateTransaction()
    {
        using var db = TestDbContextFactory.CreateContext();

        var customerService = new CustomerService(db);
        var accountService = new AccountService(db);
        var txService = new TransactionService(db);

        var customer = await customerService.CreateCustomerAsync(
            "Cliente Retiro",
            new DateTime(1990, 1, 1),
            "Femenino",
            2000m
        );

        var account = await accountService.CreateAccountAsync(customer.Id, 500m);

        var tx = await txService.WithdrawAsync(account.AccountNumber, 200m);

        Assert.Equal(200m, tx.Amount);
        Assert.Equal(300m, tx.BalanceAfterTransaction);

        var balance = await accountService.GetBalanceAsync(account.AccountNumber);
        Assert.Equal(300m, balance);
    }

    [Fact]
    public async Task Withdraw_WithInsufficientFunds_ShouldThrow()
    {
        using var db = TestDbContextFactory.CreateContext();

        var customerService = new CustomerService(db);
        var accountService = new AccountService(db);
        var txService = new TransactionService(db);

        var customer = await customerService.CreateCustomerAsync(
            "Cliente Sin Fondos",
            new DateTime(1990, 1, 1),
            "Masculino",
            1000m
        );

        var account = await accountService.CreateAccountAsync(customer.Id, 100m);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await txService.WithdrawAsync(account.AccountNumber, 200m);
        });

        Assert.Contains("Insufficient", ex.Message);
    }

    [Fact]
    public async Task GetTransactions_ShouldReturnChronologicalHistory()
    {
        using var db = TestDbContextFactory.CreateContext();

        var customerService = new CustomerService(db);
        var accountService = new AccountService(db);
        var txService = new TransactionService(db);

        var customer = await customerService.CreateCustomerAsync(
            "Cliente Historial",
            new DateTime(1990, 1, 1),
            "Femenino",
            1500m
        );

        var account = await accountService.CreateAccountAsync(customer.Id, 0m);

        await txService.DepositAsync(account.AccountNumber, 100m);
        await txService.DepositAsync(account.AccountNumber, 50m);
        await txService.WithdrawAsync(account.AccountNumber, 30m);

        var txs = await txService.GetTransactionsAsync(account.AccountNumber);

        Assert.Equal(3, txs.Count);
        Assert.True(txs.SequenceEqual(txs.OrderBy(t => t.CreatedAt)));
    }
}
