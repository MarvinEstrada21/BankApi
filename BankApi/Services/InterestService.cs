using BankApi.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Services;

public class InterestService : IInterestService
{
    private readonly BankDbContext _db;

    public InterestService(BankDbContext db)
    {
        _db = db;
    }

    public async Task ApplyMonthlyInterestAsync(string accountNumber, decimal annualRate)
    {
        if (annualRate < 0)
            throw new ArgumentException("Rate must be non-negative.", nameof(annualRate));

        var account = await _db.Accounts
            .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);

        if (account is null)
            throw new InvalidOperationException("Account not found.");

        // Interés simple mensual = saldo * (tasa anual / 12)
        var monthlyRate = annualRate / 12m;
        var interest = account.Balance * monthlyRate;

        if (interest <= 0)
            return;

        account.Balance += interest;

        _db.Transactions.Add(new Domain.Transaction
        {
            AccountId = account.Id,
            Type = Domain.TransactionType.Deposit,
            Amount = interest,
            BalanceAfterTransaction = account.Balance
        });

        await _db.SaveChangesAsync();
    }
}
