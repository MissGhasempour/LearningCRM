#region Dashboard HTTP Endpoint

using LearningCRM.Application.Dashboard.DTOs;
using LearningCRM.Application.Dashboard.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LearningCRM.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/dashboard")]
public class DashboardController(
    IDashboardService dashboardService
) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DashboardSummaryResponse>> Get(
        CancellationToken cancellationToken = default)
    {
        var result = await dashboardService.GetSummaryAsync(cancellationToken);
        return Ok(result);
    }
}

#endregion
