using BankApi.Domain;
using BankApi.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Services;

public class CustomerService : ICustomerService
{
    private readonly BankDbContext _db;

    public CustomerService(BankDbContext db)
    {
        _db = db;
    }

    public async Task<Customer> CreateCustomerAsync(string name, DateTime birthDate, string gender, decimal income)
    {
        var customer = new Customer
        {
            Name = name,
            BirthDate = birthDate,
            Gender = gender,
            Income = income
        };

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();

        return customer;
    }

    public Task<Customer?> GetByIdAsync(int id)
    {
        return _db.Customers
            .Include(c => c.Accounts)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}
