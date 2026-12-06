using System.Net;
using System.Net.Http.Json;
using System.Text;
using YuiHalil.Dto.Transactions;
using YuiHalil.Entity.Enums;
using YuiHalil.Model.Exceptions;
using YuiHalil.Model.Paging;
using YuiHalil.Tests.Integration.Infrastructure;
using static YuiHalil.Tests.Integration.Infrastructure.TestApi;

namespace YuiHalil.Tests.Integration;

[Collection(ApiCollection.Name)]
public sealed class TransactionFlowTests(ApiFixture fixture)
{
    [Fact]
    public async Task DepositWithdrawTransfer_UpdatesBalancesAndHistory()
    {
        var admin = await fixture.Api.CreateAdminClientAsync();
        var customer = await CreateCustomerAsync(admin);
        var source = await CreateAccountAsync(admin, customer.Id);
        var target = await CreateAccountAsync(admin, customer.Id);

        await DepositAsync(admin, source.Id, 500m);

        var withdraw = await admin.PostAsJsonAsync(
            $"/api/accounts/{source.Id}/withdrawals", new CashOperationRequest(120.50m, "ATM"), JsonOptions);
        await ReadAsync<TransactionResponse>(withdraw, HttpStatusCode.Created);

        var transfer = await admin.PostAsJsonAsync(
            "/api/transfers", new TransferRequest(source.Id, target.AccountNo, 79.50m, "Rent"), JsonOptions);
        var transferResult = await ReadAsync<TransactionResponse>(transfer, HttpStatusCode.Created);

        Assert.Equal(TransactionStatus.Completed, transferResult.Status);
        Assert.Equal(300m, (await GetAccountAsync(admin, source.Id)).Balance);
        Assert.Equal(79.50m, (await GetAccountAsync(admin, target.Id)).Balance);

        var history = await ReadAsync<PagedResult<AccountTransactionResponse>>(
            await admin.GetAsync($"/api/accounts/{source.Id}/transactions"), HttpStatusCode.OK);

        Assert.Equal(3, history.TotalCount);
        Assert.Equal(TransactionType.Transfer, history.Items[0].Type);
        Assert.Equal(TransactionDirection.Out, history.Items[0].Direction);
        Assert.Equal(target.Id, history.Items[0].CounterpartyAccountId);
        Assert.Equal(target.AccountNo, history.Items[0].CounterpartyAccountNo);
        Assert.Equal("Test Customer", history.Items[0].CounterpartyName);

        var detail = await ReadAsync<TransactionDetailResponse>(
            await admin.GetAsync($"/api/transactions/{transferResult.Id}"), HttpStatusCode.OK);
        Assert.Equal(source.AccountNo, detail.Source!.AccountNo);
        Assert.Equal(target.AccountNo, detail.Target!.AccountNo);
    }

    [Fact]
    public async Task Receipt_CompletedTransaction_ReturnsPdf()
    {
        var admin = await fixture.Api.CreateAdminClientAsync();
        var customer = await CreateCustomerAsync(admin);
        var account = await CreateAccountAsync(admin, customer.Id);
        var deposit = await DepositAsync(admin, account.Id, 250m);

        var response = await admin.GetAsync($"/api/transactions/{deposit.Id}/receipt");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        var content = await response.Content.ReadAsByteArrayAsync();
        Assert.Equal("%PDF", Encoding.ASCII.GetString(content, 0, 4));
    }

    [Fact]
    public async Task Withdraw_MoreThanBalance_Returns422AndStoresFailedTransaction()
    {
        var admin = await fixture.Api.CreateAdminClientAsync();
        var customer = await CreateCustomerAsync(admin);
        var account = await CreateAccountAsync(admin, customer.Id);
        await DepositAsync(admin, account.Id, 50m);

        var response = await admin.PostAsJsonAsync(
            $"/api/accounts/{account.Id}/withdrawals", new CashOperationRequest(80m, null), JsonOptions);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(ErrorCodes.InsufficientBalance, await ReadErrorCodeAsync(response));
        Assert.Equal(50m, (await GetAccountAsync(admin, account.Id)).Balance);

        var failed = await ReadAsync<PagedResult<AccountTransactionResponse>>(
            await admin.GetAsync($"/api/accounts/{account.Id}/transactions?status=Failed"), HttpStatusCode.OK);

        var item = Assert.Single(failed.Items);
        Assert.Equal(ErrorCodes.InsufficientBalance, item.FailureReason);

        // No receipt for a failed transaction.
        var receipt = await admin.GetAsync($"/api/transactions/{item.Id}/receipt");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, receipt.StatusCode);
        Assert.Equal(ErrorCodes.ReceiptNotAvailable, await ReadErrorCodeAsync(receipt));
    }

    [Fact]
    public async Task Deposit_InvalidAmount_Returns400()
    {
        var admin = await fixture.Api.CreateAdminClientAsync();
        var customer = await CreateCustomerAsync(admin);
        var account = await CreateAccountAsync(admin, customer.Id);

        var response = await admin.PostAsJsonAsync(
            $"/api/accounts/{account.Id}/deposits", new CashOperationRequest(10.123m, null), JsonOptions);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Transfer_ToPassiveAccount_Returns422()
    {
        var admin = await fixture.Api.CreateAdminClientAsync();
        var customer = await CreateCustomerAsync(admin);
        var source = await CreateAccountAsync(admin, customer.Id);
        var target = await CreateAccountAsync(admin, customer.Id);
        await DepositAsync(admin, source.Id, 100m);

        var deactivate = await admin.PatchAsJsonAsync(
            $"/api/accounts/{target.Id}/status", new { status = "Passive" }, JsonOptions);
        Assert.Equal(HttpStatusCode.OK, deactivate.StatusCode);

        var response = await admin.PostAsJsonAsync(
            "/api/transfers", new TransferRequest(source.Id, target.AccountNo, 10m, null), JsonOptions);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(ErrorCodes.AccountInactive, await ReadErrorCodeAsync(response));
        Assert.Equal(100m, (await GetAccountAsync(admin, source.Id)).Balance);
    }
}
