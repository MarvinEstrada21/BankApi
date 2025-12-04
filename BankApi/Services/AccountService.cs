using BankApi.Domain;
using BankApi.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Services;

public class AccountService : IAccountService
{
    private readonly BankDbContext _db;

    public AccountService(BankDbContext db)
    {
        _db = db;
    }

    public async Task<Account> CreateAccountAsync(int customerId, decimal initialBalance)
    {
        var customer = await _db.Customers.FindAsync(customerId);
        if (customer is null)
        {
            throw new InvalidOperationException("Customer not found");
        }

        var account = new Account
        {
            CustomerId = customerId,
            AccountNumber = await GenerateUniqueAccountNumberAsync(),
            Balance = initialBalance
        };

        _db.Accounts.Add(account);

        if (initialBalance > 0)
        {
            _db.Transactions.Add(new Transaction
            {
                Account = account,
                Type = TransactionType.Deposit,
                Amount = initialBalance,
                BalanceAfterTransaction = initialBalance
            });
        }

        await _db.SaveChangesAsync();
        return account;
    }

    public Task<Account?> GetByAccountNumberAsync(string accountNumber)
    {
        return _db.Accounts
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);
    }

    public async Task<decimal?> GetBalanceAsync(string accountNumber)
    {
        var account = await _db.Accounts
            .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);

        return account?.Balance;
    }

    private async Task<string> GenerateUniqueAccountNumberAsync()
    {
        while (true)
        {
            // Número de cuenta de 10 caracteres
            var candidate = Guid.NewGuid().ToString("N")[..10];

            var exists = await _db.Accounts
                .AnyAsync(a => a.AccountNumber == candidate);

            if (!exists)
                return candidate;
        }
    }
}
