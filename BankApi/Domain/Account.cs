namespace BankApi.Domain;

public class Account
{
    public int Id { get; set; }                     // PK interna
    public string AccountNumber { get; set; } = ""; // debe ser único
    public decimal Balance { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
