using LearningCRM.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace LearningCRM.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _db;

       public DashboardController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult> Get(CancellationToken cancellationToken)
        {
            var now = DateTimeOffset.UtcNow;

            // محاسبه محدوده امروز بر اساس ساعت ایران
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
                "Iran Standard Time"
            );

            var localNow = TimeZoneInfo.ConvertTime(now, timeZone);

            var localToday = DateTime.SpecifyKind(
                localNow.Date,
                DateTimeKind.Unspecified
            );
            var todayStartUtc = new DateTimeOffset(
         TimeZoneInfo.ConvertTimeToUtc(localToday, timeZone)
     );
            var tomorrowStartUtc = new DateTimeOffset(
                TimeZoneInfo.ConvertTimeToUtc(
                    localToday.AddDays(1),
                    timeZone
                )
            );

            var totalCustomers = await _db.Customers.CountAsync(cancellationToken);
            var activeCustomers = await _db.Customers.CountAsync(customer => customer.IsActive, cancellationToken);

            var pendingFollowUps = await _db.CustomerFollowUps.CountAsync(followUp => !followUp.IsCompleted ,cancellationToken);
            var completedFollowUps = await _db.CustomerFollowUps.CountAsync(followUp => followUp.IsCompleted, cancellationToken);

            var overdueFollowUps = await _db.CustomerFollowUps.CountAsync(followUp => !followUp.IsCompleted && followUp.DueAt < now , cancellationToken);

            var todayFollowUps = await _db.CustomerFollowUps.CountAsync(followUp => !followUp.IsCompleted && followUp.DueAt >= todayStartUtc && followUp.DueAt < tomorrowStartUtc, cancellationToken);

            return Ok(new
            {
                totalCustomers,
                activeCustomers,
                pendingFollowUps,
                completedFollowUps,
                overdueFollowUps,
                todayFollowUps
            });

        }
    }
}
