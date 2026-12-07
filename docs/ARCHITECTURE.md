# Mimari ve Teknik Tercihler

## 1. Katmanlar

N katmanlı mimari; bağımlılıklar tek yönde, içeriden dışarıya doğru:

```
Api ──► Bll ──► Dal ──► Entity
 │       │       └────► Model ──► Entity
 │       ├────► Dto ──► Entity, Model
 │       └────► Utility
 └────► IoC ──► Bll, Dal
```

| Katman | Sorumluluk |
|---|---|
| Entity | Tablo sınıfları ve enum'lar. Hiçbir şeye bağımlı değil. |
| Model | Katmanlar arası ortak modeller: sayfalama, sorgu modelleri, rapor satırları, exception'lar. HTTP bilmez. |
| Dto | API sözleşmeleri (request/response record'ları). Entity dışarı sızmaz. |
| Dal | EF Core eşlemeleri, repository'ler, `UnitOfWork`, kilit ve rapor SQL'leri. `SaveChanges` repository'de değil UnitOfWork'tedir. |
| Bll | İş kuralları ve akışlar; yetki kontrolü (`IAccessGuard`); Mapster eşlemeleri. |
| IoC | DI kayıtları; Api'nin Dal'ı doğrudan tanımaması için. |
| Api | İnce controller'lar, FluentValidation, global exception handler, JWT. |

Neden: ödevin istediği ölçek için katmanlar sorumlulukları net ayırıyor; MediatR/CQRS gibi ek
soyutlamalar okunabilirliğe katkı vermeden karmaşıklık ekleyeceği için tercih edilmedi.
Bll, kimliği `ICurrentUser`, token üretimini `ITokenService` arayüzleriyle ister; implementasyonları Api'dedir
(bağımlılıkların tersine çevrilmesi).

## 2. Veri modeli

- `customers`, `accounts`, `transactions`, `users` — şema tamamen Flyway SQL'leriyle yönetilir.
- Para: `NUMERIC(19,4)` / `decimal`; float yok. Tutarlar API'de en fazla 2 ondalık.
- Veritabanı kısıtları son savunma hattıdır: `balance >= 0`, `amount > 0`, işlem türüne göre hangi hesap
  kolonlarının dolu olacağı, `Failed` ⇔ `failure_reason`, e-posta küçük harf, benzersiz numaralar.
- **İşlem geçmişi silinmez:** `transactions` için DELETE/TRUNCATE trigger ile engellenir; tamamlanmış/başarısız
  bir işlem değiştirilemez.
- İşlem numarası `TRX{yyyyMMdd}{sequence}`, hesap numarası `YH{sequence}`; PostgreSQL sequence'leri
  çakışmasız ve kilitsiz üretim sağlar.

### İndeksler

| İndeks | Kullanan sorgu |
|---|---|
| `ix_transactions_source_account_created_at` (kısmi) | Hesap geçmişi (giden) |
| `ix_transactions_target_account_created_at` (kısmi) | Hesap geçmişi (gelen) |
| `ix_transactions_created_at` | Tarih aralıklı raporlar |
| `ix_accounts_customer_id` | Müşterinin hesapları |
| Unique: e-posta, hesap no, işlem no | Benzersizlik + arama |

Geçmiş sorgusu `source = @id OR target = @id` şeklindedir; PostgreSQL iki kısmi indeksi BitmapOr ile birleştirir.

## 3. Eşzamanlılık ve tutarlılık

Hedef: aynı hesaba aynı anda gelen isteklerde kayıp güncelleme, eksi bakiye ve deadlock olmaması.

| İşlem | Strateji | Neden |
|---|---|---|
| Para çekme | Tek atomik `UPDATE ... SET balance = balance - @x WHERE id = @id AND status = Active AND balance >= @x` | Oku-değiştir-yaz yarışı yok; PostgreSQL satırı kendisi kilitler, koşul güncel değerle yeniden değerlendirilir. Tek tur. |
| Para yatırma | Atomik `UPDATE ... balance = balance + @x` | Aynı neden. |
| Transfer | İki hesap `SELECT ... FOR UPDATE` ile **ID sırasına göre** kilitlenir, kurallar kontrol edilir, iki bakiye ve işlem kaydı tek transaction'da yazılır | İki satır birlikte tutarlı olmalı. Sabit kilit sırası A→B ve B→A transferlerinin birbirini beklerken deadlock'a girmesini önler. |
| Hesap ekstresi | Bakiye ve hareket toplamları `REPEATABLE READ` içinde okunur | İki okuma aynı anlık görüntüden gelir; arada commit edilen işlem açılış bakiyesini bozamaz. |

Değerlendirilen alternatifler:
- **Optimistic locking (row version + retry):** çakışmanın nadir olduğu senaryoda iyi; ama aynı hesaba yoğun
  istek geldiğinde çok sayıda retry üretir. Bakiye "sıcak satır" olduğu için pessimistic tercih edildi.
- **SERIALIZABLE izolasyon:** doğru ama serialization hatalarında retry zorunlu; hedefli satır kilidi daha öngörülebilir.
- **Uygulama içi lock (SemaphoreSlim vb.):** birden fazla API örneğinde çalışmaz; kilit veritabanında olmalı.

Başarısız işlemler: bir iş kuralı ihlal edilirse transaction geri alınır, EF change tracker temizlenir ve deneme
ayrı bir kayıt olarak `Failed` durumunda yazılır. Böylece başarısız işlem istatistikleri gerçek veriden gelir.
Kayıt yazılamazsa asıl hata gizlenmez, sadece loglanır.

Doğrulama: integration testleri gerçek PostgreSQL'de 80 paralel karşılıklı transfer, 30 paralel çekme ve
25 paralel transfer gönderir; toplam paranın korunduğunu, bakiyenin eksiye düşmediğini ve deadlock olmadığını doğrular.

## 4. Raporlama

- Özet: tür × durum bazında `GROUP BY` ile tek sorgu; sonuç Bll'de giriş (yatırma), çıkış (çekme), transfer hacmi,
  başarı oranı ve en sık hata nedenlerine dönüştürülür.
- Dönemsel: `date_trunc(unit, created_at, 'UTC')` ile günlük/haftalık(pazartesi)/aylık gruplama; işlem olmayan
  dönemler sıfır olarak doldurulur (grafik için kesintisiz seri).
- Hesap ekstresi: `SUM(...) FILTER (WHERE ...)` ile tek sorguda giriş/çıkış toplamları; açılış bakiyesi güncel
  bakiyeden geriye doğru hesaplanır.
- Rapor aralığı en fazla 731 gün; böylece sorgu maliyeti sınırlıdır.

## 5. Hata yönetimi, validasyon ve güvenlik

- Girdi biçimi FluentValidation ile (Api), iş kuralları servislerde (Bll) kontrol edilir.
- Hatalar RFC 7807 ProblemDetails + sabit `errorCode`; 500'lerde iç detay dönmez, sadece loglanır.
- JWT (HMAC-SHA256), roller Admin/Customer; tüm API controller'ları kimlik ister (`MapControllers().RequireAuthorization()`),
  login `[AllowAnonymous]`. Global fallback policy kullanılmadı; Scalar'ın statik dosyalarını da engelliyordu.
- Kaynak bazlı yetki: müşteri yalnızca kendi verisine erişir (`IAccessGuard`).
- Şifreler ASP.NET Core Identity `PasswordHasher` (PBKDF2) ile saklanır; hatalı girişte e-postanın var olup
  olmadığı açığa çıkmaz; login IP başına rate limit'lidir.
- Gizli değerler (bağlantı, imza anahtarı) environment değişkenlerinden gelir; repodaki değerler sadece geliştirme içindir.

## 6. Performans ve ölçeklenebilirlik

- Tüm I/O async; liste ve geçmiş sorguları veritabanında sayfalanır (en fazla 100 kayıt), okuma sorguları `AsNoTracking`.
- Bakiye güncellemeleri tek SQL ifadesi; transaction'lar kısa tutulur, kilitler commit'e kadar sürer.
- Raporlar sadece toplulaştırılmış sonucu belleğe alır.
- API durumsuzdur (JWT); yatay olarak çoğaltılabilir, tutarlılık veritabanı kilitleriyle korunur.

## 7. Bilinçli olarak kapsam dışı / geliştirme önerileri

- **Idempotency-Key:** ağ hatasıyla tekrar gönderilen transferin iki kez işlenmesini engellemek için.
- **Keyset pagination:** çok derin sayfalarda `OFFSET` maliyetini önlemek için.
- **Büyük hacimde:** `transactions` tablosunu tarihe göre partition'lamak, raporlar için özet tablo / materialized
  view veya read replica kullanmak.
- **Çoklu para birimi:** şu an yalnızca TRY; kur çevrimi kapsam dışı.
- **Outbox / event yayınlama:** bildirim veya entegrasyon ihtiyacında.
