using BankApi.Services;
using BankApi.Tests.Infrastructure;
using Xunit;

namespace BankApi.Tests.Services;

public class CustomerServiceTests
{
    [Fact]
    public async Task CreateCustomer_ShouldPersistCustomer()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateContext();
        var service = new CustomerService(db);

        // Act
        var customer = await service.CreateCustomerAsync(
            name: "Marvin Estrada",
            birthDate: new DateTime(1995, 1, 1),
            gender: "Masculino",
            income: 1000m
        );

        // Assert
        Assert.True(customer.Id > 0);
        Assert.Equal("Marvin Estrada", customer.Name);

        var fromDb = await service.GetByIdAsync(customer.Id);
        Assert.NotNull(fromDb);
        Assert.Equal(customer.Id, fromDb!.Id);
    }
}
