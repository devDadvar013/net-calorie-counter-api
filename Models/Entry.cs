using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CalorieCounter.Api.Models;

/// <summary>
/// وعده غذایی — معادل EntrySchema در NestJS (کالکشن entries با _id رشته‌ای).
/// </summary>
public class Entry
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string UserId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public double Calories { get; set; }

    public double Protein { get; set; }

    public double Carbs { get; set; }

    public double Fat { get; set; }

    /// <summary>کلید روز YYYY-MM-DD</summary>
    public string Date { get; set; } = string.Empty;
}
