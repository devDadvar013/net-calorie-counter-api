# کالری‌شمار — بک‌اند ASP.NET Core

بازنویسی بک‌اند NestJS کالری‌شمار با **ASP.NET Core 8** و **MongoDB**، با **دقیقاً همان آدرس‌های API**.

## آدرس‌های API (یکسان با NestJS)

```text
POST /api/auth/login · POST /api/auth/register · GET /api/auth/me
GET  /api/entries?date=YYYY-MM-DD · POST /api/entries
DELETE /api/entries/:id · DELETE /api/entries?date=...
GET  /api/goal · PUT /api/goal
GET  /api/foods?q=...
```

## پیش‌نیاز

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (یا جدیدتر) — روی این ماشین به‌صورت user-local در `~/.dotnet` نصب شده است.

## اجرا

```bash
cd CalorieCounter.Api
dotnet restore
dotnet run
```

سرور روی `http://localhost:3000` بالا می‌آید (همان پورت NestJS — پس اول NestJS را متوقف کنید، یا پورت را با `ASPNETCORE_URLS=http://localhost:5000` عوض کنید).

## پیکربندی

اتصال MongoDB از این ترتیب خوانده می‌شود:

1. متغیر محیطی `MONGODB_URI`
2. `appsettings.Development.json` → `MongoDb:ConnectionString`

فایل `appsettings.Development.json` شامل آدرس اتصال است و در `.gitignore` قرار دارد (secret وارد git نمی‌شود).

سایر تنظیمات در `appsettings.json`:

- `Jwt:Secret` — کلید امضای JWT. **باید حداقل ۳۲ بایت باشد** (الزام HS256 در .NET؛ کلید کوتاه‌تر خطای `IDX10720` می‌دهد).
- `Demo:Email` / `Demo:Password` / `Demo:Name` — کاربر پیش‌فرض (پیش‌فرض `demo@calorie.app` / `demo1234` / `کاربر نمونه`).

## نکات محیط اجرا

- **TLS 1.2 اجباری:** در `Program.cs` برای سازگاری با تونل‌های VPN که دست‌تکانی TLS 1.3 را می‌شکنند، `SslSettings.EnabledSslProtocols = Tls12` تنظیم شده است (Atlas از TLS 1.2 پشتیبانی می‌کند).
- **claim های JWT:** با `options.MapInboundClaims = false` نام اصلی claim ها (مثل `sub`) حفظ می‌شود.
- **اتصال مستقیم (غیر SRV):** در این محیط DNS محلی رکوردهای `mongodb.net` را resolve نمی‌کند؛ به همین دلیل در `appsettings.Development.json` از `mongodb://` با نام سه shard + `replicaSet` + `authSource=admin` استفاده شده و نام shard ها در فایل hosts ویندوز به IP نگاشت شده‌اند. در محیطی با DNS سالم، همان `mongodb+srv://` اصلی هم کار می‌کند.

## اعتبار پیش‌فرض

```text
ایمیل: demo@calorie.app
رمز:   demo1234
```

در اولین اجرا، کاربر پیش‌فرض و ۵ وعده نمونه به‌صورت خودکار seed می‌شوند.
