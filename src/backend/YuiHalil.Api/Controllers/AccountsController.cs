using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YuiHalil.Bll.Services.Interfaces;
using YuiHalil.Dto.Accounts;
using YuiHalil.Dto.Transactions;
using YuiHalil.Model.Paging;
using YuiHalil.Model.Queries;
using YuiHalil.Model.Security;

namespace YuiHalil.Api.Controllers;

[ApiController]
[Route("api/accounts")]
[Produces("application/json")]
public sealed class AccountsController(IAccountService accountService, ITransactionService transactionService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<AccountResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<AccountResponse>> Create(CreateAccountRequest request, CancellationToken ct)
    {
        var account = await accountService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
    }

    /// <summary>Account details including the current balance.</summary>
    [HttpGet("{id:long}")]
    [ProducesResponseType<AccountResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountResponse>> GetById(long id, CancellationToken ct)
        => Ok(await accountService.GetByIdAsync(id, ct));

    /// <summary>Activates or deactivates an account. Passive accounts cannot send or receive money.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpPatch("{id:long}/status")]
    [ProducesResponseType<AccountResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountResponse>> UpdateStatus(long id, UpdateAccountStatusRequest request, CancellationToken ct)
        => Ok(await accountService.UpdateStatusAsync(id, request, ct));

    /// <summary>
    /// Transaction history of the account. Filters: date range (from inclusive, to exclusive), type, status
    /// and amount range. Sorting by createdAt or amount; paged.
    /// </summary>
    [HttpGet("{id:long}/transactions")]
    [ProducesResponseType<PagedResult<AccountTransactionResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<AccountTransactionResponse>>> GetTransactions(
        long id,
        [FromQuery] TransactionHistoryQuery query,
        CancellationToken ct)
        => Ok(await transactionService.GetAccountHistoryAsync(id, query, ct));
}
