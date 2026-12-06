using System.Net;
using System.Net.Http.Json;
using YuiHalil.Dto.Transactions;
using YuiHalil.Tests.Integration.Infrastructure;
using static YuiHalil.Tests.Integration.Infrastructure.TestApi;

namespace YuiHalil.Tests.Integration;

/// <summary>
/// Fires many requests at the same accounts at once against a real PostgreSQL. Without proper locking
/// these tests lose updates, overdraw accounts or deadlock.
/// </summary>
[Collection(ApiCollection.Name)]
public sealed class ConcurrencyTests(ApiFixture fixture)
{
    [Fact]
    public async Task ParallelOpposingTransfers_DoNotDeadlockAndKeepTotalBalance()
    {
        const int transfersPerDirection = 40;
        const decimal amount = 10m;

        var admin = await fixture.Api.CreateAdminClientAsync();
        var customer = await CreateCustomerAsync(admin);
        var accountA = await CreateAccountAsync(admin, customer.Id);
        var accountB = await CreateAccountAsync(admin, customer.Id);
        await DepositAsync(admin, accountA.Id, 1_000m);
        await DepositAsync(admin, accountB.Id, 1_000m);

        // A→B and B→A at the same time is the classic deadlock case; ordered locking prevents it.
        var requests = Enumerable.Range(0, transfersPerDirection)
            .SelectMany(_ => new[]
            {
                new TransferRequest(accountA.Id, accountB.AccountNo, amount, null),
                new TransferRequest(accountB.Id, accountA.AccountNo, amount, null)
            })
            .Select(request => admin.PostAsJsonAsync("/api/transfers", request, JsonOptions));

        var responses = await Task.WhenAll(requests);

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.Created, response.StatusCode));
        var balanceA = (await GetAccountAsync(admin, accountA.Id)).Balance;
        var balanceB = (await GetAccountAsync(admin, accountB.Id)).Balance;
        Assert.Equal(2_000m, balanceA + balanceB);
        Assert.Equal(1_000m, balanceA);
        Assert.Equal(1_000m, balanceB);
    }

    [Fact]
    public async Task ParallelWithdrawals_NeverOverdrawTheAccount()
    {
        const int attempts = 30;
        const decimal amount = 10m;

        var admin = await fixture.Api.CreateAdminClientAsync();
        var customer = await CreateCustomerAsync(admin);
        var account = await CreateAccountAsync(admin, customer.Id);
        await DepositAsync(admin, account.Id, 100m);

        var responses = await Task.WhenAll(Enumerable.Range(0, attempts).Select(_ =>
            admin.PostAsJsonAsync($"/api/accounts/{account.Id}/withdrawals", new CashOperationRequest(amount, null), JsonOptions)));

        // Exactly 100 / 10 = 10 withdrawals can succeed; the rest must be rejected, never overdraw.
        Assert.Equal(10, responses.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(attempts - 10, responses.Count(r => r.StatusCode == HttpStatusCode.UnprocessableEntity));
        Assert.Equal(0m, (await GetAccountAsync(admin, account.Id)).Balance);
    }

    [Fact]
    public async Task ParallelTransfersFromOneAccount_SpendOnlyAvailableBalance()
    {
        const int attempts = 25;

        var admin = await fixture.Api.CreateAdminClientAsync();
        var customer = await CreateCustomerAsync(admin);
        var source = await CreateAccountAsync(admin, customer.Id);
        var target = await CreateAccountAsync(admin, customer.Id);
        await DepositAsync(admin, source.Id, 200m);

        var responses = await Task.WhenAll(Enumerable.Range(0, attempts).Select(_ =>
            admin.PostAsJsonAsync("/api/transfers", new TransferRequest(source.Id, target.AccountNo, 20m, null), JsonOptions)));

        Assert.Equal(10, responses.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(0m, (await GetAccountAsync(admin, source.Id)).Balance);
        Assert.Equal(200m, (await GetAccountAsync(admin, target.Id)).Balance);
    }
}
