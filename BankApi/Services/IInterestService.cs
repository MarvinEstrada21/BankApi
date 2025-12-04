namespace BankApi.Services;

public interface IInterestService
{
    /// Aplica intereses a una cuenta dado un interés anual
    Task ApplyMonthlyInterestAsync(string accountNumber, decimal annualRate);
}
