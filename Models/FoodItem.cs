namespace CalorieCounter.Api.Models;

/// <summary>
/// آیتم کتابخانه غذاها — همان ساختار FoodItem در NestJS.
/// </summary>
public class FoodItem
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public double Calories { get; set; }

    public double Protein { get; set; }

    public double Carbs { get; set; }

    public double Fat { get; set; }
}
