using BankApi.Domain;
using BankApi.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Services;

public class TransactionService : ITransactionService
{
    private readonly BankDbContext _db;

    public TransactionService(BankDbContext db)
    {
        _db = db;
    }

    public async Task<Transaction> DepositAsync(string accountNumber, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.", nameof(amount));

        var account = await _db.Accounts
            .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);

        if (account is null)
            throw new InvalidOperationException("Account not found.");

        account.Balance += amount;

        var tx = new Transaction
        {
            AccountId = account.Id,
            Type = TransactionType.Deposit,
            Amount = amount,
            BalanceAfterTransaction = account.Balance
        };

        _db.Transactions.Add(tx);
        await _db.SaveChangesAsync();

        return tx;
    }

    public async Task<Transaction> WithdrawAsync(string accountNumber, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.", nameof(amount));

        var account = await _db.Accounts
            .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);

        if (account is null)
            throw new InvalidOperationException("Account not found.");

        if (account.Balance < amount)
            throw new InvalidOperationException("Insufficient funds.");

        account.Balance -= amount;

        var tx = new Transaction
        {
            AccountId = account.Id,
            Type = TransactionType.Withdrawal,
            Amount = amount,
            BalanceAfterTransaction = account.Balance
        };

        _db.Transactions.Add(tx);
        await _db.SaveChangesAsync();

        return tx;
    }

    public async Task<IReadOnlyList<Transaction>> GetTransactionsAsync(string accountNumber)
    {
        var account = await _db.Accounts
            .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);

        if (account is null)
            throw new InvalidOperationException("Account not found.");

        return await _db.Transactions
            .Where(t => t.AccountId == account.Id)
            .OrderBy(t => t.CreatedAt)
            .ToListAsync();
    }
}
