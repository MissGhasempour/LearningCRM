#region Customer Follow Up HTTP Endpoints
using LearningCRM.Application.CustomerFollowUps.DTOs;
using LearningCRM.Application.CustomerFollowUps.Interfaces;
using LearningCRM.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LearningCRM.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/customers/{customerId:int}/followups")]
public class CustomerFollowUpsController(ICustomerFollowUpService followUpService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CustomerFollowUp>>> GetAll(int customerId,
        [FromQuery] string? status = null, CancellationToken cancellationToken = default)
        => ToHttpResult(await followUpService.GetAllAsync(customerId, status, cancellationToken));

    [HttpGet("{followUpId:int}")]
    public async Task<ActionResult<CustomerFollowUp>> GetById(int customerId,
        int followUpId, CancellationToken cancellationToken = default)
    {
        var followUp = await followUpService.GetByIdAsync(customerId, followUpId, cancellationToken);
        if (followUp is null)
            return NotFound(new { message = "پیگیری پیدا نشد." });
        return Ok(followUp);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerFollowUp>> Create(int customerId,
        [FromBody] CreateCustomerFollowUpRequest request, CancellationToken cancellationToken = default)
    {
        var result = await followUpService.CreateAsync(customerId, request, cancellationToken);
        if (result.Status != FollowUpResultStatus.Success)
            return ToHttpResult(result);

        var followUp = result.Data
            ?? throw new InvalidOperationException("Missing created follow-up.");

        return CreatedAtAction(nameof(GetById),
            new { customerId, followUpId = followUp.Id }, followUp);
    }

    [HttpPut("{followUpId:int}/status")]
    public async Task<ActionResult<CustomerFollowUp>> UpdateStatus(int customerId,
        int followUpId, [FromBody] UpdateFollowUpStatusRequest request,
        CancellationToken cancellationToken = default)
        => ToHttpResult(await followUpService.UpdateStatusAsync(
            customerId, followUpId, request, cancellationToken));

    [HttpPut("{followUpId:int}")]
    public async Task<ActionResult<CustomerFollowUp>> Update(int customerId,
        int followUpId, [FromBody] UpdateCustomerFollowUpRequest request,
        CancellationToken cancellationToken = default)
        => ToHttpResult(await followUpService.UpdateAsync(
            customerId, followUpId, request, cancellationToken));

    [HttpDelete("{followUpId:int}")]
    public async Task<ActionResult> Delete(int customerId, int followUpId,
        CancellationToken cancellationToken = default)
    {
        if (!await followUpService.DeleteAsync(customerId, followUpId, cancellationToken))
            return NotFound(new { message = "پیگیری پیدا نشد." });
        return NoContent();
    }

    private ActionResult<T> ToHttpResult<T>(FollowUpResult<T> result) where T : class
    {
        return result.Status switch
        {
            FollowUpResultStatus.Success => Ok(result.Data),
            FollowUpResultStatus.NotFound => NotFound(new { message = result.ErrorMessage }),
            FollowUpResultStatus.InvalidRequest => BadRequest(new { message = result.ErrorMessage }),
            _ => throw new InvalidOperationException("Unexpected follow-up result.")
        };
    }
}
#endregion
