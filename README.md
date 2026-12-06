# YUI Halil Project — Finansal İşlem ve Para Transferi Sistemi

Müşterilerin hesaplarında bakiye tuttuğu, para yatırıp çekebildiği ve hesaplar arası transfer yapabildiği bir finansal işlem sistemi.

> Bu README geliştirme ilerledikçe güncellenecektir.

## Teknolojiler
- .NET 10, ASP.NET Core Web API, EF Core (Npgsql)
- PostgreSQL, Flyway (SQL migration)
- Docker Compose

## Proje yapısı
```
db/sql/              Flyway migration dosyaları
src/backend/         N katmanlı backend (Api, Bll, Dal, Dto, Entity, IoC, Model, Utility)
tests/               Unit ve integration testleri
```
