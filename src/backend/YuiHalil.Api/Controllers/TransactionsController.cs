using Microsoft.AspNetCore.Mvc;
using YuiHalil.Bll.Services.Interfaces;
using YuiHalil.Dto.Transactions;

namespace YuiHalil.Api.Controllers;

[ApiController]
[Produces("application/json")]
public sealed class TransactionsController(ITransactionService transactionService) : ControllerBase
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

    /// <summary>Moves money between two accounts atomically.</summary>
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

    [HttpGet("api/transactions/{id:long}")]
    [ProducesResponseType<TransactionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransactionResponse>> GetById(long id, CancellationToken ct)
        => Ok(await transactionService.GetByIdAsync(id, ct));
}
