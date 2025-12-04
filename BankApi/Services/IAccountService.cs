using BankApi.Domain;

namespace BankApi.Services;

public interface IAccountService
{
    Task<Account> CreateAccountAsync(int customerId, decimal initialBalance);
    Task<Account?> GetByAccountNumberAsync(string accountNumber);
    Task<decimal?> GetBalanceAsync(string accountNumber);
}
