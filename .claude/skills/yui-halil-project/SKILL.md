---
name: yui-halil-project
description: YUI Teknoloji teknik ödevi (Finansal İşlem ve Para Transferi Sistemi) üzerinde çalışırken uyulacak kararlar, katman kuralları, kod örnekleri ve yol haritası. Bu projede her işe başlamadan önce oku.
---

# yui_halil_project — Çalışma Kuralları

Ödev: https://www.yuiteknoloji.com/kariyer/teknik-odev/finansal-islem-sistemi/
GitHub: https://github.com/Zhalil24/yui-odev-halil-tpzks5 (private, branch: main)
Yerel klasör: C:\Users\User\Desktop\yui_halil_project

## 1. Temel ilke: öğrenerek ve yaparak, sade tutarak
- Karmaşık gitmiyoruz. Ödevin istemediği soyutlama yok (MediatR, CQRS, event sourcing, mikroservis YOK).
- Her adımdan ÖNCE kısaca anlat: ne yapacağız, neden, alternatifi neydi, neden onu seçmedik. Halil teknik mülakatta kodu kendisi anlatacak.
- Küçük adımlar. Bir adım = bir mantıksal iş = bir commit.
- Adım bitince Halil Windows'ta build/test çalıştırır, çıktıyı paylaşır. Geçmeden sonraki adıma geçilmez.
- Tek ortam var: **dev**. Ortam bazlı config (staging/prod/ci) kurulmaz.

## 2. Teknoloji kararları (kesinleşti)
| Konu | Seçim |
|---|---|
| Backend | .NET 10 (LTS), ASP.NET Core Web API, controller tabanlı |
| Mimari | N katmanlı: Api, Bll, Dal, Dto, Entity, IoC, Model, Utility (önek: `YuiHalil`) |
| ORM | EF Core + Npgsql. **EF migration kullanılmaz.** |
| Migration | **Flyway** — resmi açık kaynak Docker imajı `flyway/flyway` (Apache 2.0). Repoya Flyway/JRE binary'si GİRMEZ, sadece SQL dosyaları. |
| Mapping | **Mapster** (MIT). AutoMapper kullanılmaz (15+ ticari lisans, 14.x'te yamasız güvenlik açığı). |
| Validasyon | FluentValidation (validator'lar Api katmanında) |
| Hata | ProblemDetails + `IExceptionHandler` |
| Log | Yerleşik `ILogger` |
| API doküman | Yerleşik OpenAPI + Scalar UI |
| Auth | JWT (token üretimi Api katmanında), roller Admin/Customer, `users` tablosu, şifre hash: `PasswordHasher<T>` |
| DB | PostgreSQL |
| Test | xUnit (Assert) + NSubstitute + Testcontainers (gerçek PostgreSQL). FluentAssertions kullanılmaz (v8 ticari lisans). |
| Frontend | React 19 + TypeScript + Vite + MUI v7 + **Redux Toolkit** (state) + React Router v7 + axios (interceptor'lı) + Recharts |
| Docker | docker-compose: postgres, flyway (migrate edip kapanır), api, web (nginx; /api'yi api'ye proxy'ler) |

## 3. Klasör yapısı
```
yui_halil_project/
├─ db/
│  └─ sql/                         # Flyway migration'ları: V1__create_customers.sql ...
├─ Directory.Build.props / Directory.Packages.props (merkezi paket sürümleri) / global.json
├─ src/
│  ├─ backend/
│  │  ├─ YuiHalil.slnx            # backend solution (VS'de sadece backend açılır; testleri de içerir)
│  │  ├─ YuiHalil.Api/
│  │  ├─ YuiHalil.Bll/
│  │  ├─ YuiHalil.Dal/
│  │  ├─ YuiHalil.Dto/
│  │  ├─ YuiHalil.Entity/
│  │  ├─ YuiHalil.IoC/
│  │  ├─ YuiHalil.Model/
│  │  └─ YuiHalil.Utility/
│  └─ frontend/                    # React + TS + MUI
├─ tests/
│  └─ YuiHalil.Tests/
├─ docker-compose.yml
└─ README.md
```

## 4. Katmanlar: ne nereye yazılır

| Proje | İçerir | İçermez | Referans |
|---|---|---|---|
| Entity | Tablo sınıfları, `BaseEntity`, DB'ye yazılan enum'lar | İş kuralı, EF attribute'u, DTO | — |
| Model | `PagedResult<T>`, sorgu/filtre modelleri (API `[FromQuery]` girdileri dahil), rapor satır modelleri, exception sınıfları, `ErrorCodes` | HTTP bilgisi (status code), EF | — |
| Dto | API request/response record'ları | Entity'nin kendisi, iş mantığı | Entity (enum), Model |
| Utility | Bağımlılığı olmayan saf yardımcılar (UTC dönüşümü, tarih aralığı vb.) | DB, servis | — |
| Dal | `AppDbContext`, EF configuration'ları, repository + interface'leri, `UnitOfWork`, kilit SQL'leri | İş kuralı, `SaveChanges` repository içinde | Entity, Model |
| Bll | Servis + interface'leri, iş kuralları, Mapster mapping config'leri | HTTP/Controller bilgisi, DbContext'e doğrudan erişim | Dal, Dto, Model, Utility |
| IoC | `AddDal()`, `AddBll()` DI extension'ları | İş mantığı | Bll, Dal |
| Api | Controller, validator, exception handler, filter, JWT token üretimi, `ICurrentUser` implementasyonu, Program.cs | İş kuralı, DbContext | Bll, Dto, IoC |

Kesin kurallar:
- Controller ince: validate → servisi çağır → sonucu döndür. if/else iş kuralı yok.
- Repository'ler `GenericRepository<T>`'den türer ve **asla** `SaveChanges` çağırmaz. Kaydetme ve transaction `IUnitOfWork` üzerinden servisten yönetilir. (Transferde atomiklik buna bağlı.)
- Servisler entity değil DTO döndürür. Entity Api katmanına çıkmaz.
- Her şey async; her metot `CancellationToken ct` alır ve aşağı geçirir. `.Result` / `.Wait()` YASAK.
- Exception'lar Model'de HTTP bilmez; hangi exception'ın hangi status code olduğu Api'deki exception handler'da belirlenir.
- REST isimlendirme: çoğul isim, fiil yok. `GET /api/customers`, `POST /api/accounts/{id}/deposit` gibi (`getcustomers` gibi fiil içeren yollar KULLANILMAZ).
- Response'lar wrapper'sız (`{ data: ... }` yok). Başarıda DTO, hatada ProblemDetails.
- Para: `decimal` / `NUMERIC(19,4)`. float/double yok.
- Zaman: DB'de `TIMESTAMPTZ`, C#'ta `DateTime` her zaman UTC (`DateTime.UtcNow`).

## 5. Kod örnekleri (şablon — yeni kod bunlara benzemeli)

### 5.1 Entity
```csharp
namespace YuiHalil.Entity.Entities;

public abstract class BaseEntity
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class Account : BaseEntity
{
    public string AccountNo { get; set; } = default!;
    public long CustomerId { get; set; }
    public string Currency { get; set; } = default!;
    public decimal Balance { get; set; }
    public AccountStatus Status { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Customer Customer { get; set; } = default!;
}
```
```csharp
namespace YuiHalil.Entity.Enums;

public enum AccountStatus { Active = 1, Passive = 2 }
public enum TransactionType { Deposit = 1, Withdraw = 2, Transfer = 3 }
public enum TransactionStatus { Pending = 1, Completed = 2, Failed = 3 }
```

### 5.2 Model (ortak modeller ve exception'lar)
```csharp
namespace YuiHalil.Model.Paging;

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, long TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public record PageQuery
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
```
```csharp
namespace YuiHalil.Model.Exceptions;

public abstract class AppException(string errorCode, string message) : Exception(message)
{
    public string ErrorCode { get; } = errorCode;
}

public sealed class NotFoundException(string errorCode, string message) : AppException(errorCode, message);
public sealed class BusinessRuleException(string errorCode, string message) : AppException(errorCode, message);
public sealed class ConflictException(string errorCode, string message) : AppException(errorCode, message);

public static class ErrorCodes
{
    public const string CustomerNotFound = "CUSTOMER_NOT_FOUND";
    public const string EmailAlreadyExists = "EMAIL_ALREADY_EXISTS";
    public const string AccountNotFound = "ACCOUNT_NOT_FOUND";
    public const string AccountInactive = "ACCOUNT_INACTIVE";
    public const string InsufficientBalance = "INSUFFICIENT_BALANCE";
    public const string SameAccountTransfer = "SAME_ACCOUNT_TRANSFER";
    public const string CurrencyMismatch = "CURRENCY_MISMATCH";
}
```

### 5.3 Dto (request/response record'ları)
```csharp
namespace YuiHalil.Dto.Customers;

public sealed record CreateCustomerRequest(string FirstName, string LastName, string Email, string? PhoneNumber);
public sealed record UpdateCustomerRequest(string FirstName, string LastName, string? PhoneNumber);
public sealed record CustomerResponse(long Id, string FirstName, string LastName, string Email, string? PhoneNumber, DateTime CreatedAt);

```
```csharp
// Model/Queries — sorgu modelleri Model'dedir; Dal da kullanabilsin diye.
public sealed record CustomerListQuery : PageQuery
{
    public string? Search { get; init; }
}
```
```csharp
namespace YuiHalil.Dto.Transactions;

public sealed record TransferRequest(long SourceAccountId, long TargetAccountId, decimal Amount, string? Description);
public sealed record TransactionResponse(
    long Id, string TransactionNo, TransactionType Type, TransactionStatus Status,
    long? SourceAccountId, long? TargetAccountId, decimal Amount, string? FailureReason, DateTime CreatedAt);
```

### 5.4 Dal — DbContext ve configuration
```csharp
namespace YuiHalil.Dal.Context;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
```
```csharp
namespace YuiHalil.Dal.Configurations;

public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.AccountNo).HasColumnName("account_no");
        builder.Property(x => x.CustomerId).HasColumnName("customer_id");
        builder.Property(x => x.Currency).HasColumnName("currency");
        builder.Property(x => x.Balance).HasColumnName("balance").HasPrecision(19, 4);
        builder.Property(x => x.Status).HasColumnName("status");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");

        builder.HasOne(x => x.Customer).WithMany(x => x.Accounts).HasForeignKey(x => x.CustomerId);
    }
}
```
> Şema Flyway SQL'inde tanımlıdır; configuration sadece eşleme yapar. snake_case için `EFCore.NamingConventions` paketi EF Core 10 sürümüyle uyumluysa `UseSnakeCaseNamingConvention()` kullanılıp `HasColumnName` satırları kaldırılabilir (ilk adımda kontrol et).

### 5.5 Dal — Generic repository ve UnitOfWork
`IGenericRepository<TEntity>` / `GenericRepository<TEntity>` her entity repository'sinin tabanıdır:
`GetByIdAsync`, `GetAsync(filter, asNoTracking)`, `GetListAsync(filter)` (no-tracking, Id sıralı), `AnyAsync`,
`CountAsync`, `AddAsync`, `AddRangeAsync`, `Update`, `UpdateRange`.
Bilinçli tercihler: async, `SaveChanges` YOK (UnitOfWork'te), `Delete` YOK (finansal kayıt silinmez).
Basit sorgular generic metotlarla servisten yapılır (`customerRepository.AnyAsync(x => x.Email == email, ct)`);
özel SQL/kilit/sayfalama gerektirenler özel repository'de isimli metot olur. Open generic DI'a kayıtlıdır.
```csharp
public interface IAccountRepository : IGenericRepository<Account>
{
    Task<long?> GetCustomerIdAsync(long accountId, CancellationToken ct);
    Task<IReadOnlyList<Account>> GetForUpdateAsync(IReadOnlyCollection<long> accountIds, CancellationToken ct);
}

public sealed class AccountRepository(AppDbContext context) : GenericRepository<Account>(context), IAccountRepository
{
    // Satırları ID sırasıyla kilitler (deadlock önleme). Transaction içinde çağrılmalıdır.
    public async Task<IReadOnlyList<Account>> GetForUpdateAsync(IReadOnlyCollection<long> accountIds, CancellationToken ct)
    {
        var ids = accountIds.Distinct().ToArray();
        return await Table
            .FromSql($"SELECT * FROM accounts WHERE id = ANY({ids}) ORDER BY id FOR UPDATE")
            .ToListAsync(ct);
    }
}
```
```csharp
namespace YuiHalil.Dal;

public sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct) => context.SaveChangesAsync(ct);

    public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> action, CancellationToken ct)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(ct);
        try
        {
            var result = await action();
            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return result;
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            context.ChangeTracker.Clear(); // başarısız denemenin değişiklikleri sonraki kayda sızmasın
            throw;
        }
    }
}
```
- Sadece okuma yapan sorgularda `AsNoTracking()` kullan.
- Liste sorguları sayfalı olur; sayfalama DB'de yapılır (`Skip/Take` + `CountAsync`), bellekte değil.
- Para düşen tek hesaplı işlemlerde (çekme) atomik koşullu update tercih edilir:
  `ExecuteUpdateAsync(... WHERE id = @id AND status = Active AND balance >= @amount)`; 0 satır dönerse sebep ayrıca sorgulanır.

### 5.6 Bll — Mapping (Mapster)
```csharp
namespace YuiHalil.Bll.Mappings;

public sealed class TransactionMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Transaction, TransactionResponse>();
        // Özel eşleme gerekirse: .Map(dest => dest.X, src => src.Y)
    }
}
```
Kullanım: `entity.Adapt<CustomerResponse>()`, `list.Adapt<List<CustomerResponse>>()`.

### 5.7 Bll — Servis (basit CRUD örneği)
```csharp
namespace YuiHalil.Bll.Services.Interfaces;

public interface ICustomerService
{
    Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken ct);
    Task<CustomerResponse> UpdateAsync(long id, UpdateCustomerRequest request, CancellationToken ct);
    Task<CustomerResponse> GetByIdAsync(long id, CancellationToken ct);
    Task<PagedResult<CustomerResponse>> GetListAsync(CustomerListQuery query, CancellationToken ct);
}
```
```csharp
namespace YuiHalil.Bll.Services;

public sealed class CustomerService(
    ICustomerRepository customerRepository,
    IUnitOfWork unitOfWork) : ICustomerService
{
    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await customerRepository.EmailExistsAsync(email, ct))
            throw new ConflictException(ErrorCodes.EmailAlreadyExists, $"Email '{email}' is already registered.");

        var customer = request.Adapt<Customer>();
        customer.Email = email;
        customer.CreatedAt = DateTime.UtcNow;

        await customerRepository.AddAsync(customer, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return customer.Adapt<CustomerResponse>();
    }

    public async Task<CustomerResponse> GetByIdAsync(long id, CancellationToken ct)
    {
        var customer = await customerRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(ErrorCodes.CustomerNotFound, $"Customer {id} was not found.");

        return customer.Adapt<CustomerResponse>();
    }

    // UpdateAsync, GetListAsync aynı desende.
}
```

### 5.8 Bll — Servis (transfer: kilit + transaction + başarısız kayıt)
```csharp
public async Task<TransactionResponse> TransferAsync(TransferRequest request, CancellationToken ct)
{
    if (request.SourceAccountId == request.TargetAccountId)
        throw new BusinessRuleException(ErrorCodes.SameAccountTransfer, "Source and target accounts must differ.");

    try
    {
        var transaction = await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var accounts = await accountRepository.GetForUpdateAsync(
                [request.SourceAccountId, request.TargetAccountId], ct);

            var source = FindOrThrow(accounts, request.SourceAccountId);
            var target = FindOrThrow(accounts, request.TargetAccountId);

            EnsureActive(source);
            EnsureActive(target);
            EnsureSameCurrency(source, target);
            EnsureSufficientBalance(source, request.Amount);

            var now = DateTime.UtcNow;
            source.Balance -= request.Amount;
            source.UpdatedAt = now;
            target.Balance += request.Amount;
            target.UpdatedAt = now;

            var entity = new Transaction
            {
                TransactionNo = await transactionNumberGenerator.NextAsync(ct),
                Type = TransactionType.Transfer,
                Status = TransactionStatus.Completed,
                SourceAccountId = source.Id,
                TargetAccountId = target.Id,
                Amount = request.Amount,
                Description = request.Description,
                CreatedAt = now,
                CompletedAt = now
            };
            await transactionRepository.AddAsync(entity, ct);
            return entity;
        }, ct);

        logger.LogInformation("Transfer {TransactionNo} completed", transaction.TransactionNo);
        return transaction.Adapt<TransactionResponse>();
    }
    catch (AppException ex)
    {
        await RecordFailedAsync(TransactionType.Transfer, request.SourceAccountId, request.TargetAccountId,
            request.Amount, ex.ErrorCode, ct);
        throw;
    }
}
```
- Başarısız işlem, rollback'ten SONRA ayrı kayıtla `Failed` olarak yazılır (istatistik için).
- Kural kontrolleri (`EnsureActive`, `EnsureSufficientBalance`...) servis içinde private metot ya da ayrı küçük bir `AccountRules` sınıfı; tekrar edilmez.

### 5.9 Api — Controller
```csharp
namespace YuiHalil.Api.Controllers;

[ApiController]
[Route("api/customers")]
public sealed class CustomersController(ICustomerService customerService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CustomerResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> Create(CreateCustomerRequest request, CancellationToken ct)
    {
        var customer = await customerService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType<CustomerResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerResponse>> GetById(long id, CancellationToken ct)
        => Ok(await customerService.GetByIdAsync(id, ct));

    [HttpGet]
    public async Task<ActionResult<PagedResult<CustomerResponse>>> GetList([FromQuery] CustomerListQuery query, CancellationToken ct)
        => Ok(await customerService.GetListAsync(query, ct));

    [HttpPut("{id:long}")]
    public async Task<ActionResult<CustomerResponse>> Update(long id, UpdateCustomerRequest request, CancellationToken ct)
        => Ok(await customerService.UpdateAsync(id, request, ct));
}
```

### 5.10 Api — Validator
```csharp
namespace YuiHalil.Api.Validators.Customers;

public sealed class CreateCustomerRequestValidator : AbstractValidator<CreateCustomerRequest>
{
    public CreateCustomerRequestValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.PhoneNumber).MaximumLength(20);
    }
}
```
Validator'lar bir action filter (`ValidationFilter`) ile otomatik çalışır; hata 400 ProblemDetails (`errors` alanıyla) döner. Validator = girdi biçimi; iş kuralı (bakiye, aktiflik) Bll'de.

### 5.11 Api — Global exception handler
```csharp
namespace YuiHalil.Api.ExceptionHandling;

public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        var (status, title, errorCode) = exception switch
        {
            NotFoundException e => (StatusCodes.Status404NotFound, "Not Found", e.ErrorCode),
            ConflictException e => (StatusCodes.Status409Conflict, "Conflict", e.ErrorCode),
            BusinessRuleException e => (StatusCodes.Status422UnprocessableEntity, "Business rule violation", e.ErrorCode),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error", "INTERNAL_ERROR")
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled exception");
        else
            logger.LogWarning("Handled {ErrorCode}: {Message}", errorCode, exception.Message);

        httpContext.Response.StatusCode = status;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails =
            {
                Status = status,
                Title = title,
                Detail = status == StatusCodes.Status500InternalServerError ? null : exception.Message,
                Extensions = { ["errorCode"] = errorCode }
            }
        });
    }
}
```
500'de iç detay (stack trace, exception mesajı) istemciye dönmez; sadece loglanır.

### 5.12 IoC
```csharp
namespace YuiHalil.IoC;

public static class DependencyInjection
{
    public static IServiceCollection AddDal(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        return services;
    }

    public static IServiceCollection AddBll(this IServiceCollection services)
    {
        TypeAdapterConfig.GlobalSettings.Scan(typeof(CustomerService).Assembly);

        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ITransactionService, TransactionService>();
        return services;
    }
}
```
Program.cs'te: `builder.Services.AddDal(builder.Configuration).AddBll();`
Connection string environment variable'dan gelir (`ConnectionStrings__Default`); şifre repoya yazılmaz.

### 5.13 Utility
```csharp
namespace YuiHalil.Utility.Dates;

public static class DateRangeHelper
{
    public static DateTime StartOfPeriod(DateTime utcDate, ReportPeriod period) => period switch
    {
        ReportPeriod.Daily => utcDate.Date,
        ReportPeriod.Weekly => utcDate.Date.AddDays(-(((int)utcDate.DayOfWeek + 6) % 7)), // Pazartesi
        ReportPeriod.Monthly => new DateTime(utcDate.Year, utcDate.Month, 1, 0, 0, 0, DateTimeKind.Utc),
        _ => throw new ArgumentOutOfRangeException(nameof(period))
    };
}
```
Utility'ye sadece bağımlılığı olmayan, saf yardımcılar girer.

## 6. Veritabanı ve Flyway

### 6.1 Flyway kuralları
- Dosyalar `db/sql/` altında, isim formatı: `V{n}__{açıklama}.sql` → `V1__create_customers.sql`, `V2__create_accounts.sql` ...
- Çalışmış migration dosyası ASLA değiştirilmez (checksum bozulur). Düzeltme = yeni `V{n+1}` dosyası.
- Migration'larda sadece şema; örnek/dummy veri yok.
- `SET ROLE`, kullanıcıya özel komut, şifre yok.
- Tek ortam (dev). `flyway.toml` kullanılmaz; ayarlar docker-compose environment'ından gelir.
- `cleanDisabled` her zaman true.

### 6.2 docker-compose'daki Flyway servisi (şablon)
```yaml
  flyway:
    image: flyway/flyway:11
    command: migrate
    environment:
      FLYWAY_URL: jdbc:postgresql://postgres:5432/${POSTGRES_DB}
      FLYWAY_USER: ${POSTGRES_USER}
      FLYWAY_PASSWORD: ${POSTGRES_PASSWORD}
      FLYWAY_CLEAN_DISABLED: "true"
      FLYWAY_VALIDATE_MIGRATION_NAMING: "true"
    volumes:
      - ./db/sql:/flyway/sql:ro
    depends_on:
      postgres:
        condition: service_healthy
```
`api` servisi `depends_on: flyway: condition: service_completed_successfully` ile migration bittikten sonra başlar.

### 6.3 SQL stili (örnek)
```sql
-- V1__create_customers.sql
CREATE TABLE customers (
    id            BIGINT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
    first_name    VARCHAR(100) NOT NULL,
    last_name     VARCHAR(100) NOT NULL,
    email         VARCHAR(200) NOT NULL,
    phone_number  VARCHAR(20)  NULL,
    created_at    TIMESTAMPTZ  NOT NULL DEFAULT now(),
    updated_at    TIMESTAMPTZ  NULL,
    CONSTRAINT uq_customers_email UNIQUE (email)
);
```
- Tablo/kolon snake_case, tablo adı çoğul.
- Constraint isimleri açık: `pk_`, `fk_`, `uq_`, `ck_`, index `ix_`.
- Para `NUMERIC(19,4)`; `ck_accounts_balance_non_negative CHECK (balance >= 0)`, `CHECK (amount > 0)`.
- Her FK kolonu ve sık filtrelenen kolon için index; geçmiş sorgusu için `(source_account_id, created_at DESC)` ve `(target_account_id, created_at DESC)`.
- İşlem no ve hesap no Postgres sequence'lerinden üretilir (`transaction_no_seq`, `account_no_seq`).
- `transactions` tablosunda DELETE trigger ile engellenir (geçmiş silinmez).

### 6.4 Tablolar
- `customers`: id, first_name, last_name, email (unique), phone_number, created_at, updated_at
- `accounts`: id, account_no (unique), customer_id (FK), currency (CHAR(3), şimdilik 'TRY'), balance, status, created_at, updated_at
- `transactions`: id, transaction_no (unique), type, status, source_account_id (FK, null olabilir), target_account_id (FK, null olabilir), amount, description, failure_reason, created_at, completed_at
- `users`: id, email (unique), password_hash, role, customer_id (FK, null olabilir), created_at

## 7. Concurrency
- Transfer: `GetForUpdateAsync` ile iki hesap `FOR UPDATE` kilitlenir; kilit sırası her zaman ID'ye göre artan (deadlock önleme).
- Çekme: atomik koşullu UPDATE.
- Yatırma: `balance = balance + @amount` atomik UPDATE (veya kilitli okuma).
- Başarısız işlem ayrı kayıtla `Failed` yazılır.
- Zorunlu integration testi: paralel transferler sonrası toplam para sabit ve hiçbir bakiye negatif değil.

## 8. Test
- Proje: `tests/YuiHalil.Tests` (gerekirse Unit/Integration ayrılır).
- İsim: `MethodName_Scenario_ExpectedResult` → `TransferAsync_InsufficientBalance_ThrowsBusinessRuleException`.
- Unit: servis kuralları (repository'ler mock'lanır; NSubstitute).
- Integration: Testcontainers PostgreSQL; fixture `db/sql/V*.sql` dosyalarını sürüm sırasıyla uygular (Flyway ile aynı sıra), API `WebApplicationFactory` ile test edilir.

## 9. Kod standartları
- Kod, tablo, kolon, endpoint, commit mesajı İngilizce. README ve mimari doküman Türkçe.
- File-scoped namespace, primary constructor, `sealed` (kalıtım gerekmiyorsa), nullable açık.
- Magic string/number yok; sabit ve enum kullan.
- Her yeni iş kuralı için unit test.

## 10. Git / commit kuralları
- Commitleri Claude atar ama Halil'in adı ve e-postasıyla.
- Commit mesajında Claude/Anthropic'e ait HİÇBİR satır olmaz (Co-Authored-By, Claude-Session, "Generated with" vb. yok).
- Conventional Commits, İngilizce, kısa: `feat: add account deposit endpoint`, `chore: init solution structure`, `test: add transfer concurrency test`, `docs:`, `fix:`, `refactor:`.
- Push'u Halil yapar (ya da açıkça isterse).
- Bu skill dosyası repoda `.claude/skills/yui-halil-project/SKILL.md` altında tutulur (Halil onayladı).

## 11. Çalışma ortamı notları
- Claude'un komut çalıştırdığı ortam ayrı bir Linux VM: git ve Node var; .NET SDK ve Docker YOK.
- `dotnet build/test`, `docker compose` komutlarını Halil Windows'ta çalıştırır.
- Klasörde dosya silme varsayılan kapalı; git commit için silme izni gerekir.
- Commit kimliği: `Halil Zilif <93616680+Zhalil24@users.noreply.github.com>` (repo-local git config).
- Halil'in makinesinde şu an .NET 9 SDK var; .NET 10 SDK kurulmalı (`winget install Microsoft.DotNet.SDK.10`).

## 12. Yol haritası (ilerledikçe işaretle)
- [x] 1. Repo iskeleti: src/backend/YuiHalil.slnx + 8 proje + test projesi, merkezi paket sürümleri, .gitignore, .editorconfig
- [x] 2. Flyway SQL migration'ları (V1 customers, V2 accounts, V3 transactions, V4 append-only trigger'lar, V5 users)
- [x] 3. Entity'ler, DbContext (snake_case eşleme), Repository + UnitOfWork
- [x] 4. Api altyapısı: GlobalExceptionHandler, ProblemDetails, ValidationFilter, OpenAPI + Scalar, health
- [x] 5. Müşteri API'leri
- [x] 6. Hesap API'leri
- [x] 7. Para yatırma ve çekme (atomik koşullu UPDATE, Failed kaydı)
- [x] 8. Transfer (ID sıralı FOR UPDATE) + concurrency integration testleri
- [x] 9. İşlem geçmişi: filtreler, sayfalama, sıralama, detay
- [x] 10. Raporlama (özet, dönemsel, hesap ekstresi — REPEATABLE READ)
- [x] 11. JWT yetkilendirme (Admin/Customer, IAccessGuard, login rate limit, admin bootstrap)
- [x] 12. API Dockerfile + docker-compose (postgres → flyway → api)
- [x] 13. Frontend (React + TS + MUI + Redux Toolkit) + nginx/compose web servisi
- [x] 14. README + docs/ARCHITECTURE.md + docs/API.md + .http örnekleri
- [ ] 15. Halil'in Windows'ta `dotnet build` / `dotnet test` / `docker compose up --build` doğrulaması ve düzeltmeler
      (backend, .NET SDK olmayan ortamda derlenmeden yazıldı; SQL migration'lar PostgreSQL 16'da doğrulandı;
      frontend npm erişimi olmadan yazıldı, sadece TS sözdizimi kontrol edildi → `npm install && npm run build` doğrulanmalı)

### Frontend kuralları
- Klasörler: `api/` (axios instance + interceptor + endpoint modülleri), `store/` (slice'lar, `createApiThunk`, listener),
  `pages/` (route başına, veri çeker), `components/` (sunum), `layouts/`, `routes/`, `types/` (DTO karşılıkları), `utils/`.
- Sunucu çağrıları sadece thunk'lar üzerinden; component doğrudan api modülü çağırmaz.
- Hatalar interceptor'da `ApiError`'a çevrilir; 401'de `logout`. Store, interceptor'a `setupInterceptors` ile main.tsx'te verilir (döngüsel import yok).
- Yan etkiler reducer'da değil: oturum saklama `sessionListener` (listener middleware) ile.
- Typed hook'lar: `useAppDispatch` / `useAppSelector`. Mutasyonlarda `dispatch(thunk(arg)).unwrap()` + bildirim slice'ı.
- UI metinleri Türkçe; kod İngilizce.

### Uygulanan ek kararlar
- Sorgu/filtre modelleri (`CustomerListQuery`, `TransactionHistoryQuery`, `DateRangeQuery`) Model'de; Api `[FromQuery]` ile doğrudan kullanır.
- Rapor satırları (`TypeStatusAggregate`, `PeriodAggregate`, `AccountMovementTotals`) Model'de; Dal döner, Bll DTO'ya çevirir.
- `ICurrentUser` ve `ITokenService` Bll'de arayüz, Api'de implementasyon (bağımlılığın tersine çevrilmesi).
- Para yatırma/çekme/transfer tek şablon metot üzerinden: `TransactionService.ExecuteAsync`.
- Test: unit (NSubstitute) + integration (Testcontainers, `db/sql` dosyaları sırayla uygulanır).

## 13. Ödev kontrol listesi (teslimden önce hepsi tamam olmalı)
- [ ] Müşteri oluşturma/güncelleme/listeleme
- [ ] Müşteriye birden fazla hesap; hesap detayı ve bakiye; aktif/pasif
- [ ] Yatırma, çekme, transfer; tutar ve bakiye kontrolleri
- [ ] Benzersiz işlem numarası; işlem durumları
- [ ] Geçmiş: hesap bazlı, tarih/tür/min-max tutar filtresi, sayfalama, sıralama, detay
- [ ] Rapor: toplam giriş/çıkış, günlük/haftalık/aylık, hesap bazlı, başarılı/başarısız istatistikleri
- [ ] Unit + integration testleri
- [ ] SQL migration'lar
- [ ] API dokümantasyonu
- [ ] Dockerfile + docker-compose
- [ ] README (kurulum/çalıştırma)
- [ ] Mimari ve teknik tercihler dokümanı
- [ ] Arayüz (bonus)

Puanlama: Clean Code 20, Mimari/SOLID 20, SQL/DB 15, Concurrency 15, Performans 10, Hata/Güvenlik 10, Test 10, Arayüz bonus.
