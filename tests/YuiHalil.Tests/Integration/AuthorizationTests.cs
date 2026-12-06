using System.Net;
using System.Net.Http.Json;
using YuiHalil.Dto.Transactions;
using YuiHalil.Tests.Integration.Infrastructure;
using static YuiHalil.Tests.Integration.Infrastructure.TestApi;

namespace YuiHalil.Tests.Integration;

[Collection(ApiCollection.Name)]
public sealed class AuthorizationTests(ApiFixture fixture)
{
    [Fact]
    public async Task Request_WithoutToken_Returns401()
    {
        var client = fixture.Api.CreateAnonymousClient();

        var response = await client.GetAsync("/api/customers");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        var client = fixture.Api.CreateAnonymousClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new { email = ApiFixture.AdminEmail, password = "wrong-password" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Customer_CanUseOwnAccount_ButNotOthers()
    {
        var admin = await fixture.Api.CreateAdminClientAsync();
        var owner = await CreateCustomerAsync(admin);
        var stranger = await CreateCustomerAsync(admin);
        var ownAccount = await CreateAccountAsync(admin, owner.Id);
        var otherAccount = await CreateAccountAsync(admin, stranger.Id);

        var ownerClient = await fixture.Api.CreateClientAsync(owner.Email, DefaultCustomerPassword);

        await DepositAsync(ownerClient, ownAccount.Id, 25m);
        Assert.Equal(HttpStatusCode.Forbidden, (await ownerClient.GetAsync($"/api/accounts/{otherAccount.Id}")).StatusCode);

        var transferFromOther = await ownerClient.PostAsJsonAsync(
            "/api/transfers", new TransferRequest(otherAccount.Id, ownAccount.AccountNo, 1m, null), JsonOptions);
        Assert.Equal(HttpStatusCode.Forbidden, transferFromOther.StatusCode);
    }

    [Fact]
    public async Task Customer_CannotUseAdminEndpoints()
    {
        var admin = await fixture.Api.CreateAdminClientAsync();
        var customer = await CreateCustomerAsync(admin);
        var customerClient = await fixture.Api.CreateClientAsync(customer.Email, DefaultCustomerPassword);

        Assert.Equal(HttpStatusCode.Forbidden, (await customerClient.GetAsync("/api/customers")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await customerClient.GetAsync("/api/reports/summary")).StatusCode);
    }
}
