namespace CalorieCounter.Api.Dtos;

public class CreateEntryRequest
{
    /// <summary>شناسه کلاینت — اگر فرستاده شود برای idempotency استفاده می‌شود.</summary>
    public string? Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public double Calories { get; set; }

    public double Protein { get; set; }

    public double Carbs { get; set; }

    public double Fat { get; set; }

    /// <summary>کلید روز YYYY-MM-DD — اگر نباشد امروز سرور لحاظ می‌شود.</summary>
    public string? Date { get; set; }
}

public class EntryResponse
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public double Calories { get; set; }

    public double Protein { get; set; }

    public double Carbs { get; set; }

    public double Fat { get; set; }

    public string Date { get; set; } = string.Empty;
}
