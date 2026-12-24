using LearningCRM.Application.Customers.DTOs;
using LearningCRM.Infrastructure.Persistence;
using LearningCRM.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace LearningCRM.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/customers/{customerId:int}/followups")]
public class CustomerFollowUpsController : ControllerBase
{
    private readonly AppDbContext _db;

    public CustomerFollowUpsController(AppDbContext db)
    {
        _db = db;
    }

  
    [HttpGet]
    public async Task<ActionResult<List<CustomerFollowUp>>> GetAll(
    int customerId,
    [FromQuery] string? status = null)
    {
        var customerExists = await _db.Customers
            .AnyAsync(customer => customer.Id == customerId);

        if (!customerExists)
        {
            return NotFound(new
            {
                message = "مشتری پیدا نشد."
            });
        }

        var query = _db.CustomerFollowUps
            .AsNoTracking()
            .Where(followUp => followUp.CustomerId == customerId);

        var selectedStatus = status?.Trim().ToLowerInvariant();

        switch (selectedStatus)
        {
            case null:
            case "":
            case "all":
                break;

            case "pending":
                query = query.Where(followUp => !followUp.IsCompleted);
                break;

            case "completed":
                query = query.Where(followUp => followUp.IsCompleted);
                break;

            case "overdue":
                var now = DateTimeOffset.UtcNow;

                query = query.Where(followUp =>
                    !followUp.IsCompleted &&
                    followUp.DueAt < now);
                break;

            default:
                return BadRequest(new
                {
                    message = "فیلتر وضعیت معتبر نیست."
                });
        }

        var followUps = await query
            .OrderBy(followUp => followUp.IsCompleted)
            .ThenBy(followUp => followUp.DueAt)
            .ThenBy(followUp => followUp.Id)
            .ToListAsync();

        return Ok(followUps);
    }

    [HttpGet("{followUpId:int}")]
    public async Task<ActionResult<CustomerFollowUp>> GetById(
        int customerId,
        int followUpId)
    {
        var followUp = await _db.CustomerFollowUps
            .AsNoTracking()
            .FirstOrDefaultAsync(followUp =>
                followUp.Id == followUpId &&
                followUp.CustomerId == customerId);

        if (followUp == null)
        {
            return NotFound(new
            {
                message = "پیگیری پیدا نشد."
            });
        }

        return Ok(followUp);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerFollowUp>> Create(
        int customerId,
        [FromBody] CreateCustomerFollowUpRequest request)
    {
        var customerExists = await _db.Customers
            .AnyAsync(customer => customer.Id == customerId);

        if (!customerExists)
        {
            return NotFound(new
            {
                message = "مشتری پیدا نشد."
            });
        }

        var title = request.Title.Trim();

        if (string.IsNullOrWhiteSpace(title))
        {
            return BadRequest(new
            {
                message = "عنوان پیگیری الزامی است."
            });
        }

        if (!request.DueAt.HasValue)
        {
            return BadRequest(new
            {
                message = "موعد انجام الزامی است."
            });
        }

        var description = request.Description?.Trim();

        var followUp = new CustomerFollowUp
        {
            CustomerId = customerId,
            Title = title,
            Description = string.IsNullOrWhiteSpace(description)
                ? null
                : description,
            DueAt = request.DueAt.Value.ToUniversalTime(),
            IsCompleted = false,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.CustomerFollowUps.Add(followUp);

        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                customerId,
                followUpId = followUp.Id
            },
            followUp
        );
    }

    [HttpPut("{followUpId:int}/status")]
    public async Task<ActionResult<CustomerFollowUp>> UpdateStatus(int customerId, int followUpId, [FromBody] UpdateFollowUpStatusRequest request)
    {
        if(!request.IsCompleted.HasValue)
        {
            return BadRequest(new
            {
                message = "وضعیت انجام پیگیری الزامی هست."
            });
        }
        var followUp = await _db.CustomerFollowUps.FirstOrDefaultAsync(followUp => followUp.CustomerId == customerId && followUp.Id == followUpId);

        if (followUp == null) 
        {
            return NotFound(new { message = "پیگیری پیدا نشد." });
        }

        followUp.IsCompleted = request.IsCompleted.Value;

        await _db.SaveChangesAsync();

        return Ok(followUp);


    }

    [HttpPut("{followUpId:int}")]
    public async Task<ActionResult<CustomerFollowUp>> Update(int customerId, int followUpId, [FromBody] UpdateCustomerFollowUpRequest request) 
    {
        var followUp = await _db.CustomerFollowUps.FirstOrDefaultAsync(followUp => followUp.Id == followUpId && followUp.CustomerId == customerId);
        if(followUp == null)
        {
            return NotFound(new
            {
                message = "پیگیری پیدا نشد."
            });
        }

        var title = request.Title.Trim();
        if (string.IsNullOrWhiteSpace(title)) {
            return BadRequest(new
            {
                message = "عنوان پیگیری الزامی هست."
            });
        }

        if (!request.DueAt.HasValue)
        {
            return BadRequest(new
            {
                message = "موعد انجام الزامی هست."
            });
        }

        var description = request.Description?.Trim();

        followUp.Title = title; 

        followUp.Description = string.IsNullOrWhiteSpace(description) ? null : description;

        followUp.DueAt = request.DueAt.Value.ToUniversalTime();

        await _db.SaveChangesAsync();

        return Ok(followUp);


    }

    [HttpDelete("{followUpId:int}")]
    public async Task<ActionResult> Delete(int customerId, int followUpId) {
        var followUp = await _db.CustomerFollowUps.FirstOrDefaultAsync(followUp => followUp.Id == followUpId && followUp.CustomerId == customerId);

        if (followUp == null)
        {
            return NotFound(new
            {
                message = "پیگیری پیدا نشد."
            });
        }

        _db.CustomerFollowUps.Remove(followUp);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}