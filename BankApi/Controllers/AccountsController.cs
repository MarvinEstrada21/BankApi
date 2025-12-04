using BankApi.Domain;
using BankApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _accountService;
    private readonly ITransactionService _transactionService;

    public AccountsController(IAccountService accountService, ITransactionService transactionService)
    {
        _accountService = accountService;
        _transactionService = transactionService;
    }

    // POST /api/accounts
    [HttpPost]
    public async Task<ActionResult<Account>> CreateAccount(CreateAccountRequest request)
    {
        var account = await _accountService.CreateAccountAsync(
            request.CustomerId,
            request.InitialBalance
        );

        return CreatedAtAction(
            nameof(GetBalance),
            new { accountNumber = account.AccountNumber },
            account
        );
    }

    // GET /api/accounts/{accountNumber}/balance
    [HttpGet("{accountNumber}/balance")]
    public async Task<ActionResult<decimal>> GetBalance(string accountNumber)
    {
        var balance = await _accountService.GetBalanceAsync(accountNumber);
        if (balance == null)
            return NotFound("Account not found.");

        return Ok(balance);
    }

    // GET /api/accounts/{accountNumber}/transactions
    [HttpGet("{accountNumber}/transactions")]
    public async Task<ActionResult<IReadOnlyList<Transaction>>> GetTransactions(string accountNumber)
    {
        try
        {
            var txs = await _transactionService.GetTransactionsAsync(accountNumber);
            return Ok(txs);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }
}

public record CreateAccountRequest(
    int CustomerId,
    decimal InitialBalance
);
