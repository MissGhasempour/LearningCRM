using LearningCRM.Application.Customers.DTOs;
using LearningCRM.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace LearningCRM.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/followups")]
    public class FollowUpsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public FollowUpsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<FollowUpPageResponse>> GetAll(
          [FromQuery] string? status = null,
          [FromQuery] string? search = null,
          [FromQuery] int page = 1,
          [FromQuery] int pageSize = 10,
          [FromQuery] DateTimeOffset? dueFrom = null,
          [FromQuery] DateTimeOffset? dueBefore = null)
        {
            if (page < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new
                {
                    message = "شماره صفحه حداقل ۱ و تعداد هر صفحه بین ۱ تا ۱۰۰ باشد."
                });
            }

            var skip = ((long)page - 1) * pageSize;

            if (skip > int.MaxValue)
            {
                return BadRequest(new
                {
                    message = "شماره صفحه بیش از حد بزرگ است."
                });
            }

            if (dueFrom.HasValue &&
                dueBefore.HasValue &&
                dueFrom.Value >= dueBefore.Value)
            {
                return BadRequest(new
                {
                    message = "بازه موعد انجام معتبر نیست."
                });
            }

            var query =
                from followUp in _db.CustomerFollowUps.AsNoTracking()
                join customer in _db.Customers.AsNoTracking()
                    on followUp.CustomerId equals customer.Id
                select new FollowUpListItemResponse
                {
                    Id = followUp.Id,
                    CustomerId = customer.Id,
                    CustomerName = customer.FullName,
                    Title = followUp.Title,
                    Description = followUp.Description,
                    DueAt = followUp.DueAt,
                    IsCompleted = followUp.IsCompleted,
                    CreatedAt = followUp.CreatedAt
                };

            switch (status?.Trim().ToLowerInvariant())
            {
                case null:
                case "":
                case "all":
                    break;

                case "pending":
                    query = query.Where(item => !item.IsCompleted);
                    break;

                case "completed":
                    query = query.Where(item => item.IsCompleted);
                    break;

                case "overdue":
                    var now = DateTimeOffset.UtcNow;

                    query = query.Where(item =>
                        !item.IsCompleted &&
                        item.DueAt < now);
                    break;

                default:
                    return BadRequest(new
                    {
                        message = "فیلتر وضعیت معتبر نیست."
                    });
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchText = search.Trim();

                query = query.Where(item =>
                    item.CustomerName.Contains(searchText) ||
                    item.Title.Contains(searchText));
            }

            if (dueFrom.HasValue)
            {
                var from = dueFrom.Value.ToUniversalTime();

                query = query.Where(item => item.DueAt >= from);
            }

            if (dueBefore.HasValue)
            {
                var before = dueBefore.Value.ToUniversalTime();

                query = query.Where(item => item.DueAt < before);
            }
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(item => item.IsCompleted)
                .ThenBy(item => item.DueAt)
                .ThenBy(item => item.Id)
                .Skip((int)skip)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new FollowUpPageResponse
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            });
        }
    }
}
