using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Models.Dtos;
using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.AspNetCore.Mvc;

namespace AgriRental.API.Controllers.Payment;

[ApiController]
[Route("api/[controller]")]
public class WalletController : ControllerBase
{
    private readonly IWalletService _walletService;

    public WalletController(IWalletService walletService)
    {
        _walletService = walletService;
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<ActionResult<WalletDto>> GetByUserId(Guid userId, CancellationToken cancellationToken)
    {
        var wallet = await _walletService.GetByUserIdAsync(new UserId(userId), cancellationToken);
        if (wallet == null) return NotFound();
        return Ok(wallet);
    }

    [HttpGet("balance/{userId:guid}")]
    public async Task<ActionResult<decimal>> GetBalance(Guid userId, CancellationToken cancellationToken)
    {
        var balance = await _walletService.GetBalanceAsync(new UserId(userId), cancellationToken);
        return Ok(balance);
    }

    [HttpGet("transactions/{userId:guid}")]
    public async Task<ActionResult<IEnumerable<WalletTransactionDto>>> GetTransactions(
        Guid userId,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        var transactions = await _walletService.GetTransactionsAsync(new UserId(userId), fromDate, toDate, cancellationToken);
        return Ok(transactions);
    }

    [HttpPost("user/{userId:guid}")]
    public async Task<ActionResult<WalletDto>> CreateWallet(Guid userId, CancellationToken cancellationToken)
    {
        try
        {
            var wallet = await _walletService.CreateWalletAsync(new UserId(userId), cancellationToken);
            return CreatedAtAction(nameof(GetByUserId), new { userId = userId }, wallet);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("withdraw/{userId:guid}")]
    public async Task<ActionResult<WalletTransactionDto>> RequestWithdrawal(Guid userId, [FromQuery] decimal amount, CancellationToken cancellationToken)
    {
        try
        {
            var transaction = await _walletService.RequestWithdrawalAsync(new UserId(userId), amount, cancellationToken);
            return Ok(transaction);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("bank-details/{userId:guid}")]
    public async Task<ActionResult<WalletDto>> UpdateBankDetails(Guid userId, [FromBody] BankDetailsDto bankDetails, CancellationToken cancellationToken)
    {
        try
        {
            var wallet = await _walletService.UpdateBankDetailsAsync(new UserId(userId), bankDetails, cancellationToken);
            return Ok(wallet);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
