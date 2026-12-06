# YUI Halil Project — Finansal İşlem ve Para Transferi Sistemi

Müşterilerin bir veya birden fazla hesapta bakiye tuttuğu, para yatırıp çekebildiği ve hesaplar arası
transfer yapabildiği; eşzamanlı kullanıma dayanıklı bir finansal işlem API'si.

## Teknolojiler

| Alan | Seçim |
|---|---|
| Backend | .NET 10, ASP.NET Core Web API (controller), N katmanlı mimari |
| Veri erişimi | EF Core 10 + Npgsql, gerektiğinde ham SQL (`FOR UPDATE`, rapor sorguları) |
| Veritabanı | PostgreSQL 17 |
| Migration | Flyway (düz SQL, `db/sql`) |
| Validasyon / Mapping | FluentValidation, Mapster |
| PDF | QuestPDF (işlem dekontu, Community lisans) |
| Güvenlik | JWT (Admin / Customer rolleri), PBKDF2 şifre hash, login rate limit |
| Dokümantasyon | OpenAPI + Scalar UI |
| Test | xUnit, NSubstitute, Testcontainers (gerçek PostgreSQL), WebApplicationFactory |
| Frontend | React 19 + TypeScript + Vite, MUI, Redux Toolkit, React Router, axios, Recharts |
| Çalıştırma | Docker Compose (postgres → flyway → api → web) |

## Hızlı başlangıç (Docker)

Gereksinim: Docker Desktop.

```bash
docker compose up --build
```

Sıra: `postgres` sağlıklı olunca `flyway` migration'ları uygular ve kapanır; ardından `api`, en son `web` (nginx) başlar.
nginx `/api` isteklerini API container'ına yönlendirir; tarayıcı tek origin ile konuşur.

| Adres | Açıklama |
|---|---|
| http://localhost:3000 | Web arayüzü (React) |
| http://localhost:8080/scalar | API dokümantasyonu ve deneme arayüzü |
| http://localhost:8080/openapi/v1.json | OpenAPI dokümanı |
| http://localhost:8080/health | Sağlık kontrolü |

Geliştirme ortamı admin kullanıcısı (ilk açılışta oluşturulur): `admin@yui.local` / `Admin123!`

1. `POST /api/auth/login` ile token alın.
2. Scalar'da **Authentication → Bearer** alanına token'ı yapıştırın.
3. `POST /api/customers` ile müşteri (ve müşterinin giriş şifresi) oluşturun, `POST /api/accounts` ile hesap açın.

Varsayılan değerler `.env.example` dosyasındadır; değiştirmek için `.env` olarak kopyalayın.

## Lokal geliştirme

Gereksinim: .NET 10 SDK, Docker Desktop.

```bash
# Veritabanı + migration
docker compose up -d postgres flyway

# API (http://localhost:5080/scalar)
dotnet run --project src/backend/YuiHalil.Api

# Visual Studio 2026: src/backend/YuiHalil.slnx (yalnızca backend ve testleri içerir)
```

`appsettings.Development.json` lokal bağlantı bilgilerini ve geliştirme admin kullanıcısını içerir.

```bash
# Frontend (http://localhost:5173, /api istekleri Vite proxy ile 5080'e gider)
cd src/frontend
npm install
npm run dev
```

### Frontend yapısı

```
src/frontend/src/
  api/          axios instance + interceptor'lar (token ekleme, hata normalizasyonu, 401'de çıkış), endpoint modülleri
  store/        Redux Toolkit: slice'lar (auth, customers, accounts, transactions, reports, notification),
                createApiThunk (tipli hata), oturumu saklayan listener middleware
  pages/        Route başına sayfa bileşenleri (veri çeker, bileşenleri birleştirir)
  components/   Sunum bileşenleri (tablolar, dialog'lar, filtreler, grafikler)
  layouts/      Ana iskelet (üst bar + menü)
  routes/       Route tanımları ve ProtectedRoute (giriş / admin rolü)
  types/        Backend DTO'larının TypeScript karşılıkları
  utils/        Biçimlendirme, etiketler, doğrulama
```

### Migration (Flyway)

- Yeni değişiklik = yeni dosya: `db/sql/V{n}__aciklama.sql`. Uygulanmış bir dosya değiştirilmez.
- Durum: `docker compose run --rm flyway info`
- Uygula: `docker compose run --rm flyway migrate`

## Testler

```bash
dotnet test src/backend/YuiHalil.slnx
```

Integration testleri Testcontainers ile geçici bir PostgreSQL başlatır (Docker çalışıyor olmalı) ve
`db/sql` altındaki migration'ları uygular. Eşzamanlılık testleri aynı hesaplara paralel transfer ve
para çekme istekleri göndererek kilitleme stratejisini doğrular.

## Proje yapısı

```
db/sql/                    Flyway migration'ları (şema, index, trigger)
src/frontend/              React arayüzü
src/backend/
  YuiHalil.slnx            Backend solution (Visual Studio / dotnet CLI)
  YuiHalil.Api/            Controller, validator, exception handler, JWT, Program.cs
  YuiHalil.Bll/            Servisler, iş kuralları, yetki kontrolü, mapping
  YuiHalil.Dal/            DbContext, EF eşlemeleri, repository'ler, UnitOfWork
  YuiHalil.Dto/            API request / response sözleşmeleri
  YuiHalil.Entity/         Tablo sınıfları ve enum'lar
  YuiHalil.IoC/            Dependency injection kayıtları
  YuiHalil.Model/          Ortak modeller: sayfalama, sorgular, rapor satırları, exception'lar
  YuiHalil.Utility/        Bağımsız yardımcılar
tests/YuiHalil.Tests/      Unit ve integration testleri
docs/                      Mimari ve API dokümantasyonu
```

## Dokümantasyon

- [Mimari ve teknik tercihler](docs/ARCHITECTURE.md)
- [API uç noktaları](docs/API.md)
- Örnek istekler: `src/backend/YuiHalil.Api/YuiHalil.Api.http`
