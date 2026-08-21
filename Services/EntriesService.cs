using CalorieCounter.Api.Dtos;
using CalorieCounter.Api.Exceptions;
using CalorieCounter.Api.Models;
using Microsoft.AspNetCore.Http;
using MongoDB.Driver;

namespace CalorieCounter.Api.Services;

public class EntriesService
{
    private readonly IMongoCollection<Entry> _entries;

    public EntriesService(IMongoDatabase db)
    {
        _entries = db.GetCollection<Entry>("entries");
    }

    public async Task<List<EntryResponse>> ListAsync(string userId, string? date)
    {
        var day = string.IsNullOrWhiteSpace(date) ? Today() : date;

        var list = await _entries
            .Find(e => e.UserId == userId && e.Date == day)
            .SortBy(e => e.Id)
            .ToListAsync();

        return list.Select(ToResponse).ToList();
    }

    public async Task<EntryResponse> CreateAsync(string userId, CreateEntryRequest dto)
    {
        var id = string.IsNullOrWhiteSpace(dto.Id) ? Guid.NewGuid().ToString() : dto.Id;

        var filter = Builders<Entry>.Filter.And(
            Builders<Entry>.Filter.Eq(e => e.Id, id),
            Builders<Entry>.Filter.Eq(e => e.UserId, userId));

        var update = Builders<Entry>.Update
            .SetOnInsert(e => e.Name, dto.Name)
            .SetOnInsert(e => e.Calories, dto.Calories)
            .SetOnInsert(e => e.Protein, dto.Protein)
            .SetOnInsert(e => e.Carbs, dto.Carbs)
            .SetOnInsert(e => e.Fat, dto.Fat)
            .SetOnInsert(e => e.Date, string.IsNullOrWhiteSpace(dto.Date) ? Today() : dto.Date);

        var options = new FindOneAndUpdateOptions<Entry>
        {
            IsUpsert = true,
            ReturnDocument = ReturnDocument.After,
        };

        // upsert با $setOnInsert: اگر همین id قبلاً ثبت شده باشد، دوباره ساخته نمی‌شود (idempotency)
        var entry = await _entries.FindOneAndUpdateAsync(filter, update, options);
        return ToResponse(entry);
    }

    public async Task RemoveAsync(string userId, string id)
    {
        var result = await _entries.DeleteOneAsync(e => e.Id == id && e.UserId == userId);
        if (result.DeletedCount == 0)
        {
            throw new ApiException(
                StatusCodes.Status404NotFound,
                "وعده یافت نشد",
                "Not Found");
        }
    }

    public async Task<int> ClearAsync(string userId, string? date)
    {
        var filter = Builders<Entry>.Filter.Eq(e => e.UserId, userId);
        if (!string.IsNullOrWhiteSpace(date))
        {
            filter &= Builders<Entry>.Filter.Eq(e => e.Date, date);
        }

        var result = await _entries.DeleteManyAsync(filter);
        return (int)result.DeletedCount;
    }

    private static EntryResponse ToResponse(Entry entry) => new()
    {
        Id = entry.Id,
        Name = entry.Name,
        Calories = entry.Calories,
        Protein = entry.Protein,
        Carbs = entry.Carbs,
        Fat = entry.Fat,
        Date = entry.Date,
    };

    private static string Today() => DateTime.Now.ToString("yyyy-MM-dd");
}
