using CalorieCounter.Api.Models;
using MongoDB.Driver;

namespace CalorieCounter.Api.Services;

/// <summary>
/// در اولین اجرا، اگر کاربر پیش‌فرض وجود نداشته باشد آن را می‌سازد
/// و چند وعده نمونه برای امروزش اضافه می‌کند — معادل SeedService در NestJS.
/// به‌صورت پس‌زمینه اجرا می‌شود تا راه‌اندازی سرور منتظر MongoDB نماند.
/// </summary>
public class SeedService : BackgroundService
{
    private readonly IMongoCollection<User> _users;
    private readonly IMongoCollection<Entry> _entries;
    private readonly ILogger<SeedService> _logger;
    private readonly string _demoEmail;
    private readonly string _demoPassword;
    private readonly string _demoName;

    public SeedService(IMongoDatabase db, IConfiguration config, ILogger<SeedService> logger)
    {
        _users = db.GetCollection<User>("users");
        _entries = db.GetCollection<Entry>("entries");
        _logger = logger;
        _demoEmail = config["Demo:Email"] ?? "demo@calorie.app";
        _demoPassword = config["Demo:Password"] ?? "demo1234";
        _demoName = config["Demo:Name"] ?? "کاربر نمونه";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await SeedAsync(stoppingToken);
        }
        catch (Exception ex)
        {
            // اگر اتصال به MongoDB برقرار نباشد، برنامه نباید از کار بیفتد.
            _logger.LogWarning(ex, "seed کاربر پیش‌فرض انجام نشد (اتصال به MongoDB برقرار نیست)");
        }
    }

    private async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await _users
            .Find(u => u.Email == _demoEmail)
            .FirstOrDefaultAsync(cancellationToken);

        if (existing != null)
        {
            return;
        }

        var user = new User
        {
            Email = _demoEmail,
            Name = _demoName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(_demoPassword, workFactor: 10),
            Goal = 2000,
        };

        await _users.InsertOneAsync(user, cancellationToken: cancellationToken);

        var today = DateTime.Now.ToString("yyyy-MM-dd");

        var samples = new (string Name, double Calories, double Protein, double Carbs, double Fat)[]
        {
            ("تخم\u200cمرغ آب\u200cپز", 155, 13, 1.1, 11),
            ("نان سنگک", 260, 8, 55, 1),
            ("برنج پخته", 130, 2.7, 28, 0.3),
            ("سینه مرغ کبابی", 165, 31, 0, 3.6),
            ("سیب", 52, 0.3, 14, 0.2),
        };

        var entries = samples.Select(s => new Entry
        {
            Id = Guid.NewGuid().ToString(),
            UserId = user.Id,
            Name = s.Name,
            Calories = s.Calories,
            Protein = s.Protein,
            Carbs = s.Carbs,
            Fat = s.Fat,
            Date = today,
        }).ToList();

        await _entries.InsertManyAsync(entries, cancellationToken: cancellationToken);

        _logger.LogInformation(
            "کاربر پیش‌فرض ساخته شد: {Email} (با {Count} وعده نمونه)",
            _demoEmail,
            samples.Length);
    }
}
