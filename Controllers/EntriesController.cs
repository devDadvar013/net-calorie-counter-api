using System.Security.Claims;
using CalorieCounter.Api.Dtos;
using CalorieCounter.Api.Exceptions;
using CalorieCounter.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CalorieCounter.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/entries")]
public class EntriesController : ControllerBase
{
    private readonly EntriesService _entries;

    public EntriesController(EntriesService entries) => _entries = entries;

    private string UserId => User.FindFirstValue("sub")
        ?? throw new ApiException(
            StatusCodes.Status401Unauthorized,
            "توکن نامعتبر یا منقضی شده است",
            "Unauthorized");

    [HttpGet]
    public Task<List<EntryResponse>> List([FromQuery] string? date) =>
        _entries.ListAsync(UserId, date);

    [HttpPost]
    public Task<EntryResponse> Create([FromBody] CreateEntryRequest dto) =>
        _entries.CreateAsync(UserId, dto);

    [HttpDelete("{id}")]
    public async Task<object> Remove(string id)
    {
        await _entries.RemoveAsync(UserId, id);
        return new { deleted = true };
    }

    [HttpDelete]
    public async Task<object> Clear([FromQuery] string? date)
    {
        var deleted = await _entries.ClearAsync(UserId, date);
        return new { deleted };
    }
}
