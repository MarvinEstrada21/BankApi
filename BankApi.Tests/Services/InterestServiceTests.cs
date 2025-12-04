using BankApi.Services;
using BankApi.Tests.Infrastructure;
using Xunit;

namespace BankApi.Tests.Services;

public class InterestServiceTests
{
    [Fact]
    public async Task ApplyMonthlyInterest_ShouldIncreaseBalance_AndCreateTransaction()
    {
        using var db = TestDbContextFactory.CreateContext();

        var customerService = new CustomerService(db);
        var accountService = new AccountService(db);
        var interestService = new InterestService(db);

        var customer = await customerService.CreateCustomerAsync(
            "Cliente Interés",
            new DateTime(1990, 1, 1),
            "Masculino",
            3000m
        );

        var account = await accountService.CreateAccountAsync(customer.Id, 1200m);

        // 12% anual → 1% mensual
        await interestService.ApplyMonthlyInterestAsync(account.AccountNumber, annualRate: 0.12m);

        var updatedBalance = await accountService.GetBalanceAsync(account.AccountNumber);

        // 1200 + (1200 * 0.01) = 1212
        Assert.Equal(1212m, updatedBalance);

        var txs = await new TransactionService(db).GetTransactionsAsync(account.AccountNumber);
        Assert.True(txs.Count >= 2); // depósito inicial + interés
        var interestTx = txs.Last();
        Assert.Equal(12m, interestTx.Amount);
    }
}
