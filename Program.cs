using System.Security.Authentication;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using CalorieCounter.Api.Exceptions;
using CalorieCounter.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// ─────────────────────────────────────────────────────────────
// ۰) تنظیم پورت — Render پورت را از طریق متغیر محیطی PORT مشخص می‌کند
// ─────────────────────────────────────────────────────────────
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// ─────────────────────────────────────────────────────────────
// ۱) اتصال MongoDB — اول از متغیر محیطی MONGODB_URI، بعد از appsettings
// ─────────────────────────────────────────────────────────────
var mongoConnectionString =
    Environment.GetEnvironmentVariable("MONGODB_URI")
    ?? builder.Configuration["MongoDb:ConnectionString"];

if (string.IsNullOrWhiteSpace(mongoConnectionString))
{
    throw new InvalidOperationException(
        "MONGODB_URI تعریف نشده است. آن را در appsettings.Development.json یا متغیر محیطی قرار دهید.");
}

var mongoUrl = MongoUrl.Create(mongoConnectionString);

builder.Services.AddSingleton<IMongoClient>(_ =>
{
    var settings = MongoClientSettings.FromUrl(mongoUrl);

    // برخی تونل‌های VPN (مثل happ) دست‌تکانی TLS 1.3 را می‌شکنند؛
    // بنابراین صریحاً TLS 1.2 را فعال می‌کنیم (Atlas هم از آن پشتیبانی می‌کند).
    settings.SslSettings = new SslSettings
    {
        EnabledSslProtocols = SslProtocols.Tls12,
    };

    return new MongoClient(settings);
});

builder.Services.AddSingleton<IMongoDatabase>(sp =>
    sp.GetRequiredService<IMongoClient>().GetDatabase(mongoUrl.DatabaseName));

// ─────────────────────────────────────────────────────────────
// ۲) سرویس‌ها
// ─────────────────────────────────────────────────────────────
builder.Services.AddSingleton<TokenService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<EntriesService>();
builder.Services.AddScoped<GoalService>();
builder.Services.AddSingleton<FoodsService>();
builder.Services.AddHostedService<SeedService>();

// ─────────────────────────────────────────────────────────────
// ۳) احراز هویت JWT (همان تنظیمات NestJS: HS256 + ۷ روز)
// ─────────────────────────────────────────────────────────────
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? "calorie-counter-dev-secret-change-me-in-production";

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // حفظ نام اصلی claim ها — تا sub به ClaimTypes.NameIdentifier نگاشت نشود
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            NameClaimType = "sub",
        };
    });

builder.Services.AddAuthorization();

// ─────────────────────────────────────────────────────────────
// ۴) کنترلرها + خروجی JSON با نام‌گذاری camelCase (مطابق NestJS)
// ─────────────────────────────────────────────────────────────
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

// ─────────────────────────────────────────────────────────────
// ۵) CORS
// ─────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseCors();

// ─────────────────────────────────────────────────────────────
// ۶) خطاها با همان قالب NestJS: { statusCode, message, error }
// ─────────────────────────────────────────────────────────────
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (ApiException ex)
    {
        context.Response.StatusCode = ex.StatusCode;
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(new
        {
            statusCode = ex.StatusCode,
            message = ex.Message,
            error = ex.Error,
        });
    }
});

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
