using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Testing;
using YuiHalil.Dto.Accounts;
using YuiHalil.Dto.Auth;
using YuiHalil.Dto.Customers;
using YuiHalil.Dto.Transactions;

namespace YuiHalil.Tests.Integration.Infrastructure;

/// <summary>Small helpers that drive the API over HTTP, like a real client.</summary>
public sealed class TestApi(WebApplicationFactory<Program> factory)
{
    public const string DefaultCustomerPassword = "Customer123";

    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public HttpClient CreateAnonymousClient() => factory.CreateClient();

    public Task<HttpClient> CreateAdminClientAsync() => CreateClientAsync(ApiFixture.AdminEmail, ApiFixture.AdminPassword);

    public async Task<HttpClient> CreateClientAsync(string email, string password)
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password), JsonOptions);
        var login = await ReadAsync<LoginResponse>(response, HttpStatusCode.OK);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
        return client;
    }

    public static async Task<CustomerResponse> CreateCustomerAsync(HttpClient adminClient)
    {
        var email = $"customer-{Guid.NewGuid():N}@test.local";
        var request = new CreateCustomerRequest("Test", "Customer", email, null, DefaultCustomerPassword);
        var response = await adminClient.PostAsJsonAsync("/api/customers", request, JsonOptions);
        return await ReadAsync<CustomerResponse>(response, HttpStatusCode.Created);
    }

    public static async Task<AccountResponse> CreateAccountAsync(HttpClient client, long customerId)
    {
        var response = await client.PostAsJsonAsync("/api/accounts", new CreateAccountRequest(customerId, null), JsonOptions);
        return await ReadAsync<AccountResponse>(response, HttpStatusCode.Created);
    }

    public static async Task<TransactionResponse> DepositAsync(HttpClient client, long accountId, decimal amount)
    {
        var response = await client.PostAsJsonAsync(
            $"/api/accounts/{accountId}/deposits", new CashOperationRequest(amount, null), JsonOptions);
        return await ReadAsync<TransactionResponse>(response, HttpStatusCode.Created);
    }

    public static async Task<AccountResponse> GetAccountAsync(HttpClient client, long accountId)
        => await ReadAsync<AccountResponse>(await client.GetAsync($"/api/accounts/{accountId}"), HttpStatusCode.OK);

    public static async Task<T> ReadAsync<T>(HttpResponseMessage response, HttpStatusCode expectedStatus)
    {
        if (response.StatusCode != expectedStatus)
        {
            var body = await response.Content.ReadAsStringAsync();
            Assert.Fail($"Expected {(int)expectedStatus} but got {(int)response.StatusCode}: {body}");
        }

        return await response.Content.ReadFromJsonAsync<T>(JsonOptions)
               ?? throw new InvalidOperationException("Response body was empty.");
    }

    public static async Task<string?> ReadErrorCodeAsync(HttpResponseMessage response)
    {
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.TryGetProperty("errorCode", out var errorCode) ? errorCode.GetString() : null;
    }
}
