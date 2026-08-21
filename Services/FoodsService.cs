using CalorieCounter.Api.Models;

namespace CalorieCounter.Api.Services;

/// <summary>
/// کتابخانه غذاهای ایرانی — مقادیر به ازای ۱۰۰ گرم (همان لیست NestJS).
/// </summary>
public class FoodsService
{
    private static readonly FoodItem[] Library =
    {
        new() { Id = "rice", Name = "برنج پخته", Calories = 130, Protein = 2.7, Carbs = 28, Fat = 0.3 },
        new() { Id = "sangak", Name = "نان سنگک", Calories = 260, Protein = 8, Carbs = 55, Fat = 1 },
        new() { Id = "chicken", Name = "سینه مرغ کبابی", Calories = 165, Protein = 31, Carbs = 0, Fat = 3.6 },
        new() { Id = "egg", Name = "تخم\u200cمرغ آب\u200cپز", Calories = 155, Protein = 13, Carbs = 1.1, Fat = 11 },
        new() { Id = "beef", Name = "گوشت گوساله", Calories = 250, Protein = 26, Carbs = 0, Fat = 17 },
        new() { Id = "salmon", Name = "ماهی سالمون", Calories = 208, Protein = 20, Carbs = 0, Fat = 13 },
        new() { Id = "yogurt", Name = "ماست کم\u200cچرب", Calories = 63, Protein = 5, Carbs = 7, Fat = 2 },
        new() { Id = "milk", Name = "شیر کم\u200cچرب", Calories = 46, Protein = 3.4, Carbs = 5, Fat = 1 },
        new() { Id = "cheese", Name = "پنیر سفید", Calories = 300, Protein = 22, Carbs = 2, Fat = 23 },
        new() { Id = "potato", Name = "سیب\u200cزمینی آب\u200cپز", Calories = 87, Protein = 1.9, Carbs = 20, Fat = 0.1 },
        new() { Id = "pasta", Name = "ماکارونی پخته", Calories = 131, Protein = 5, Carbs = 25, Fat = 1.1 },
        new() { Id = "lentil", Name = "عدس پخته", Calories = 116, Protein = 9, Carbs = 20, Fat = 0.4 },
        new() { Id = "beans", Name = "لوبیا چیتی پخته", Calories = 120, Protein = 8.5, Carbs = 21, Fat = 0.5 },
        new() { Id = "apple", Name = "سیب", Calories = 52, Protein = 0.3, Carbs = 14, Fat = 0.2 },
        new() { Id = "banana", Name = "موز", Calories = 89, Protein = 1.1, Carbs = 23, Fat = 0.3 },
        new() { Id = "orange", Name = "پرتقال", Calories = 47, Protein = 0.9, Carbs = 12, Fat = 0.1 },
        new() { Id = "walnut", Name = "گردو", Calories = 654, Protein = 15, Carbs = 14, Fat = 65 },
        new() { Id = "almond", Name = "بادام", Calories = 579, Protein = 21, Carbs = 22, Fat = 50 },
        new() { Id = "pb", Name = "کره بادام\u200cزمینی", Calories = 588, Protein = 25, Carbs = 20, Fat = 50 },
        new() { Id = "chocolate", Name = "شکلات تلخ", Calories = 546, Protein = 4.9, Carbs = 61, Fat = 31 },
        new() { Id = "icecream", Name = "بستنی", Calories = 207, Protein = 3.5, Carbs = 24, Fat = 11 },
    };

    public IReadOnlyList<FoodItem> Search(string? query)
    {
        var q = RemoveWhitespace(query ?? string.Empty);
        if (q.Length == 0)
        {
            return Library;
        }

        return Library
            .Where(f => RemoveWhitespace(f.Name).Contains(q, StringComparison.Ordinal))
            .ToList();
    }

    private static string RemoveWhitespace(string value) =>
        string.Concat(value.Where(c => !char.IsWhiteSpace(c)));
}
