using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YuiHalil.Bll.Services.Interfaces;
using YuiHalil.Dto.Reports;
using YuiHalil.Model.Queries;
using YuiHalil.Model.Security;

namespace YuiHalil.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Produces("application/json")]
public sealed class ReportsController(IReportService reportService) : ControllerBase
{
    /// <summary>Total inflow/outflow and success/failure statistics. Default range: last 30 days.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpGet("summary")]
    [ProducesResponseType<TransactionSummaryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TransactionSummaryResponse>> GetSummary([FromQuery] DateRangeQuery query, CancellationToken ct)
        => Ok(await reportService.GetSummaryAsync(query, ct));

    /// <summary>Daily, weekly or monthly transaction report. Periods without transactions are included as zero.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpGet("periodic")]
    [ProducesResponseType<IReadOnlyList<PeriodicReportItemResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<PeriodicReportItemResponse>>> GetPeriodic([FromQuery] PeriodicReportQuery query, CancellationToken ct)
        => Ok(await reportService.GetPeriodicAsync(query, ct));

    /// <summary>Opening balance, inflow, outflow and closing balance of an account for a date range.</summary>
    [HttpGet("accounts/{accountId:long}/statement")]
    [ProducesResponseType<AccountStatementResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountStatementResponse>> GetAccountStatement(
        long accountId,
        [FromQuery] DateRangeQuery query,
        CancellationToken ct)
        => Ok(await reportService.GetAccountStatementAsync(accountId, query, ct));
}
