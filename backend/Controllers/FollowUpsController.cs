#region Follow Ups Search HTTP Endpoint
using LearningCRM.Application.CustomerFollowUps.DTOs;
using LearningCRM.Application.CustomerFollowUps.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LearningCRM.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/followups")]
public class FollowUpsController(ICustomerFollowUpService followUpService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<FollowUpPageResponse>> GetAll(
        [FromQuery] string? status = null,
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] DateTimeOffset? dueFrom = null,
        [FromQuery] DateTimeOffset? dueBefore = null,
        CancellationToken cancellationToken = default)
    {
        var result = await followUpService.SearchAsync(
            status, search, page, pageSize, dueFrom, dueBefore, cancellationToken);

        return result.Status switch
        {
            FollowUpResultStatus.Success => Ok(result.Data),
            FollowUpResultStatus.InvalidRequest => BadRequest(new { message = result.ErrorMessage }),
            _ => throw new InvalidOperationException("Unexpected follow-up search result.")
        };
    }
}
#endregion
