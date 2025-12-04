using BankApi.Domain;
using BankApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _txService;

    public TransactionsController(ITransactionService txService)
    {
        _txService = txService;
    }

    // POST /api/transactions/deposit
    [HttpPost("deposit")]
    public async Task<ActionResult<Transaction>> Deposit(DepositRequest request)
    {
        try
        {
            var tx = await _txService.DepositAsync(request.AccountNumber, request.Amount);
            return Ok(tx);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // POST /api/transactions/withdraw
    [HttpPost("withdraw")]
    public async Task<ActionResult<Transaction>> Withdraw(WithdrawRequest request)
    {
        try
        {
            var tx = await _txService.WithdrawAsync(request.AccountNumber, request.Amount);
            return Ok(tx);
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("Insufficient"))
                return BadRequest("Insufficient funds");

            return NotFound(ex.Message);
        }
    }
}

public record DepositRequest(string AccountNumber, decimal Amount);
public record WithdrawRequest(string AccountNumber, decimal Amount);
