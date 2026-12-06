using Microsoft.AspNetCore.Mvc;
using YuiHalil.Bll.Services.Interfaces;
using YuiHalil.Dto.Transactions;

namespace YuiHalil.Api.Controllers;

[ApiController]
[Produces("application/json")]
public sealed class TransactionsController(ITransactionService transactionService, IReceiptService receiptService) : ControllerBase
{
    [HttpPost("api/accounts/{accountId:long}/deposits")]
    [ProducesResponseType<TransactionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TransactionResponse>> Deposit(long accountId, CashOperationRequest request, CancellationToken ct)
    {
        var transaction = await transactionService.DepositAsync(accountId, request, ct);
        return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction);
    }

    [HttpPost("api/accounts/{accountId:long}/withdrawals")]
    [ProducesResponseType<TransactionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TransactionResponse>> Withdraw(long accountId, CashOperationRequest request, CancellationToken ct)
    {
        var transaction = await transactionService.WithdrawAsync(accountId, request, ct);
        return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction);
    }

    /// <summary>Moves money from one of the caller's accounts to the account with the given account number.</summary>
    [HttpPost("api/transfers")]
    [ProducesResponseType<TransactionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TransactionResponse>> Transfer(TransferRequest request, CancellationToken ct)
    {
        var transaction = await transactionService.TransferAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction);
    }

    /// <summary>Transaction details including sender and receiver (account number and owner).</summary>
    [HttpGet("api/transactions/{id:long}")]
    [ProducesResponseType<TransactionDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransactionDetailResponse>> GetById(long id, CancellationToken ct)
        => Ok(await transactionService.GetByIdAsync(id, ct));

    /// <summary>PDF receipt (dekont) of a completed transaction.</summary>
    [HttpGet("api/transactions/{id:long}/receipt")]
    [Produces("application/pdf")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "application/pdf")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public async Task<IActionResult> GetReceipt(long id, CancellationToken ct)
    {
        var receipt = await receiptService.GetReceiptAsync(id, ct);
        return File(receipt.Content, "application/pdf", receipt.FileName);
    }
}
