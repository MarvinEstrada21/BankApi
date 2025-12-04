using BankApi.Domain;

namespace BankApi.Services;

public interface ICustomerService
{
    Task<Customer> CreateCustomerAsync(string name, DateTime birthDate, string gender, decimal income);
    Task<Customer?> GetByIdAsync(int id);
}
