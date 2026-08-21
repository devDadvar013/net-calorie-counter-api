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
[Route("api/goal")]
public class GoalController : ControllerBase
{
    private readonly GoalService _goal;

    public GoalController(GoalService goal) => _goal = goal;

    private string UserId => User.FindFirstValue("sub")
        ?? throw new ApiException(
            StatusCodes.Status401Unauthorized,
            "توکن نامعتبر یا منقضی شده است",
            "Unauthorized");

    [HttpGet]
    public Task<GoalResponse> Get() => _goal.GetAsync(UserId);

    [HttpPut]
    public Task<GoalResponse> Set([FromBody] GoalRequest dto) => _goal.SetAsync(UserId, dto.Goal);
}
