# API Uç Noktaları

Tüm API uç noktaları (login hariç) `Authorization: Bearer <token>` ister; dokümantasyon ve health açıktır.
Canlı ve güncel doküman: `/scalar` (OpenAPI: `/openapi/v1.json`). Enum'lar JSON'da metin olarak gelir (`"Deposit"`).

## Yetki modeli

- **Admin**: her şeye erişir.
- **Customer**: yalnızca kendi müşteri kaydına, kendi hesaplarına ve bu hesapların işlemlerine erişir.
  Transferde kaynak hesap kendisine ait olmalıdır; hedef herhangi bir aktif hesap olabilir.

## Uç noktalar

| Metot | Yol | Yetki | Açıklama |
|---|---|---|---|
| POST | `/api/auth/login` | Anonim | Token alır (IP başına dakikada 10 deneme) |
| POST | `/api/customers` | Admin | Müşteri + müşterinin giriş kullanıcısını oluşturur |
| GET | `/api/customers?search=&page=&pageSize=` | Admin | Müşteri listesi (sayfalı) |
| GET | `/api/customers/{id}` | Admin / sahibi | Müşteri detayı |
| PUT | `/api/customers/{id}` | Admin / sahibi | Müşteri günceller |
| GET | `/api/customers/{id}/accounts` | Admin / sahibi | Müşterinin hesapları |
| POST | `/api/accounts` | Admin / sahibi | Hesap açar (para birimi: TRY) |
| GET | `/api/accounts/{id}` | Admin / sahibi | Hesap detayı ve bakiye |
| PATCH | `/api/accounts/{id}/status` | Admin | Hesabı aktif/pasif yapar |
| GET | `/api/accounts/{id}/transactions` | Admin / sahibi | İşlem geçmişi (filtre, sıralama, sayfalama) |
| POST | `/api/accounts/{id}/deposits` | Admin / sahibi | Para yatırma |
| POST | `/api/accounts/{id}/withdrawals` | Admin / sahibi | Para çekme |
| POST | `/api/transfers` | Admin / kaynak hesabın sahibi | Hesaplar arası transfer (alıcı **hesap numarası** ile) |
| GET | `/api/transactions/{id}` | Admin / taraf olan müşteri | İşlem detayı: gönderen ve alıcı (hesap no + ad soyad) |
| GET | `/api/transactions/{id}/receipt` | Admin / taraf olan müşteri | Başarılı işlemin PDF dekontu |
| GET | `/api/reports/summary?from=&to=` | Admin | Toplam giriş/çıkış, başarılı/başarısız istatistikleri |
| GET | `/api/reports/periodic?period=Daily\|Weekly\|Monthly&from=&to=` | Admin | Dönemsel rapor |
| GET | `/api/reports/accounts/{id}/statement?from=&to=` | Admin / sahibi | Hesap ekstresi (açılış/kapanış bakiyesi) |

### İşlem geçmişi parametreleri

| Parametre | Açıklama |
|---|---|
| `from`, `to` | Tarih aralığı (UTC). `from` dahil, `to` hariç |
| `type` | `Deposit`, `Withdraw`, `Transfer` |
| `status` | `Pending`, `Completed`, `Failed` |
| `minAmount`, `maxAmount` | Tutar aralığı |
| `sortBy` | `CreatedAt` (varsayılan) veya `Amount` |
| `sortDirection` | `Desc` (varsayılan) veya `Asc` |
| `page`, `pageSize` | Varsayılan 1 / 20, en fazla 100 |

Yanıt: `{ items, page, pageSize, totalCount, totalPages }`. Her kayıt hesabın bakış açısıyla
`direction` (`In` / `Out`) ve karşı tarafı (`counterpartyAccountId`, `counterpartyAccountNo`, `counterpartyName`) içerir:
gelen transferde gönderen, giden transferde alıcı.

## Örnekler

```http
POST /api/transfers
Content-Type: application/json

{ "sourceAccountId": 1, "targetAccountNo": "YH0000000002", "amount": 150.75, "description": "Kira" }
```

```json
{
  "id": 42,
  "transactionNo": "TRX202612060000000042",
  "type": "Transfer",
  "status": "Completed",
  "sourceAccountId": 1,
  "targetAccountId": 2,
  "amount": 150.75,
  "description": "Kira",
  "failureReason": null,
  "createdAt": "2026-12-06T20:15:00Z",
  "completedAt": "2026-12-06T20:15:00Z"
}
```

## Hata yanıtları

Hatalar RFC 7807 `application/problem+json` formatındadır ve `errorCode` alanı taşır:

```json
{
  "type": "https://tools.ietf.org/html/rfc4918#section-11.2",
  "title": "Business rule violation",
  "status": 422,
  "detail": "Account YH0000000001 does not have enough balance for 500.00.",
  "errorCode": "INSUFFICIENT_BALANCE",
  "traceId": "00-..."
}
```

| HTTP | errorCode | Ne zaman |
|---|---|---|
| 400 | — (`errors` alanı) | Girdi doğrulama hatası |
| 401 | `INVALID_CREDENTIALS` | Hatalı e-posta/şifre; token yok veya geçersiz |
| 403 | `ACCESS_DENIED` | Başka müşterinin kaynağı / yetkisiz rol |
| 404 | `CUSTOMER_NOT_FOUND`, `ACCOUNT_NOT_FOUND`, `TRANSACTION_NOT_FOUND` | Kayıt yok |
| 409 | `EMAIL_ALREADY_EXISTS`, `CONCURRENT_UPDATE` | Çakışma |
| 422 | `INSUFFICIENT_BALANCE`, `ACCOUNT_INACTIVE`, `SAME_ACCOUNT_TRANSFER`, `CURRENCY_MISMATCH`, `UNSUPPORTED_CURRENCY`, `RECEIPT_NOT_AVAILABLE` | İş kuralı ihlali |
| 429 | — | Login deneme sınırı aşıldı |
| 500 | `INTERNAL_ERROR` | Beklenmeyen hata (detay yalnızca loglanır) |

İş kuralı nedeniyle reddedilen yatırma/çekme/transfer denemeleri `Failed` durumunda ve
`failureReason` ile işlem geçmişine kaydedilir.
