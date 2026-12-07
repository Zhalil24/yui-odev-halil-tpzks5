using System.Text.Json.Serialization;
using FluentValidation;
using Scalar.AspNetCore;
using YuiHalil.Api.ExceptionHandling;
using YuiHalil.Api.Filters;
using YuiHalil.Api.OpenApi;
using YuiHalil.Api.Security;
using YuiHalil.Bll.Services.Interfaces;
using YuiHalil.IoC;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddDal(builder.Configuration.GetConnectionString("Default") ?? string.Empty)
    .AddBll();

builder.Services
    .AddControllers(options => options.Filters.Add<ValidationFilter>())
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddLoginRateLimiting(builder.Configuration);
builder.Services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());
builder.Services.AddHealthChecks();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

// Documentation and health endpoints are public; every API controller requires a valid token
// unless the action is marked [AllowAnonymous] (login).
app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();
app.MapHealthChecks("/health");
app.MapControllers().RequireAuthorization();

await EnsureInitialAdminAsync(app);

app.Run();

// Development bootstrap: creates the first admin from configuration (Admin:Email / Admin:Password).
static async Task EnsureInitialAdminAsync(WebApplication app)
{
    var email = app.Configuration["Admin:Email"];
    var password = app.Configuration["Admin:Password"];
    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
    {
        return;
    }

    await using var scope = app.Services.CreateAsyncScope();
    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
    await authService.EnsureAdminAsync(email, password, CancellationToken.None);
}

public partial class Program;
