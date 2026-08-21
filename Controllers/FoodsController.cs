using CalorieCounter.Api.Models;
using CalorieCounter.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalorieCounter.Api.Controllers;

[ApiController]
[Route("api/foods")]
public class FoodsController : ControllerBase
{
    private readonly FoodsService _foods;

    public FoodsController(FoodsService foods) => _foods = foods;

    [HttpGet]
    public IReadOnlyList<FoodItem> List([FromQuery] string? q) => _foods.Search(q);
}
