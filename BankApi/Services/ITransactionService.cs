using BankApi.Domain;

namespace BankApi.Services;

public interface ITransactionService
{
    Task<Transaction> DepositAsync(string accountNumber, decimal amount);
    Task<Transaction> WithdrawAsync(string accountNumber, decimal amount);
    Task<IReadOnlyList<Transaction>> GetTransactionsAsync(string accountNumber);
}
