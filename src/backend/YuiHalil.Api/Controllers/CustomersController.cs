using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YuiHalil.Bll.Services.Interfaces;
using YuiHalil.Dto.Accounts;
using YuiHalil.Dto.Customers;
using YuiHalil.Model.Paging;
using YuiHalil.Model.Queries;
using YuiHalil.Model.Security;

namespace YuiHalil.Api.Controllers;

[ApiController]
[Route("api/customers")]
[Produces("application/json")]
public sealed class CustomersController(ICustomerService customerService, IAccountService accountService) : ControllerBase
{
    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    [ProducesResponseType<CustomerResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> Create(CreateCustomerRequest request, CancellationToken ct)
    {
        var customer = await customerService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpGet]
    [ProducesResponseType<PagedResult<CustomerResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<CustomerResponse>>> GetList([FromQuery] CustomerListQuery query, CancellationToken ct)
        => Ok(await customerService.GetListAsync(query, ct));

    [HttpGet("{id:long}")]
    [ProducesResponseType<CustomerResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerResponse>> GetById(long id, CancellationToken ct)
        => Ok(await customerService.GetByIdAsync(id, ct));

    [HttpPut("{id:long}")]
    [ProducesResponseType<CustomerResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerResponse>> Update(long id, UpdateCustomerRequest request, CancellationToken ct)
        => Ok(await customerService.UpdateAsync(id, request, ct));

    [HttpGet("{id:long}/accounts")]
    [ProducesResponseType<IReadOnlyList<AccountResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AccountResponse>>> GetAccounts(long id, CancellationToken ct)
        => Ok(await accountService.GetByCustomerIdAsync(id, ct));
}
