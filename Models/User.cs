using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CalorieCounter.Api.Models;

/// <summary>
/// کاربر — معادل UserSchema در NestJS (کالکشن users با _id رشته‌ای).
/// </summary>
public class User
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string Email { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>هدف کالری روزانه (پیش‌فرض ۲۰۰۰)</summary>
    public int Goal { get; set; } = 2000;
}
