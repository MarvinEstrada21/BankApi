namespace BankApi.Domain;

public class Transaction
{
    public int Id { get; set; }

    public int AccountId { get; set; }
    public Account? Account { get; set; }

    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public decimal BalanceAfterTransaction { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
