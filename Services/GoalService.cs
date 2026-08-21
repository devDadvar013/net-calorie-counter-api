using CalorieCounter.Api.Dtos;
using CalorieCounter.Api.Models;
using MongoDB.Driver;

namespace CalorieCounter.Api.Services;

public class GoalService
{
    private const int DefaultGoal = 2000;

    private readonly IMongoCollection<User> _users;

    public GoalService(IMongoDatabase db)
    {
        _users = db.GetCollection<User>("users");
    }

    public async Task<GoalResponse> GetAsync(string userId)
    {
        var user = await _users.Find(u => u.Id == userId).FirstOrDefaultAsync();
        return new GoalResponse { Goal = user?.Goal ?? DefaultGoal };
    }

    public async Task<GoalResponse> SetAsync(string userId, int goal)
    {
        var value = Math.Max(0, goal);
        await _users.UpdateOneAsync(
            u => u.Id == userId,
            Builders<User>.Update.Set(u => u.Goal, value));

        return new GoalResponse { Goal = value };
    }
}
