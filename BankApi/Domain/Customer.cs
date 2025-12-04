namespace BankApi.Domain;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public DateTime BirthDate { get; set; }
    public string Gender { get; set; } = null!;
    public decimal Income { get; set; }

    // Navegación
    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}
